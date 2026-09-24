# -*- coding: utf-8 -*-
"""Smoke test runtime không UI cho launcher V24/V25.

Yêu cầu LS/GS/SQL đã chạy. Credential chỉ đọc từ biến môi trường V24_USER/V24_PASS.
Chọn client bằng V24_CLIENT_PROFILE=v24|v25 hoặc --client-profile.
"""
import ctypes
import os
import subprocess
import sys
import threading
import time

import ygame_launcher as y

LOG_ROOT = (
    os.path.dirname(sys.executable)
    if getattr(sys, "frozen", False)
    else os.path.dirname(__file__)
)
LOG = os.path.join(LOG_ROOT, "auto_e2e.log")


def log(text):
    with open(LOG, "a", encoding="utf-8") as f:
        f.write(text + "\n")


def main():
    cli_args = sys.argv[1:]
    profile_name = os.environ.get("V24_CLIENT_PROFILE", "v24").strip().lower()
    if "--client-profile" in cli_args:
        index = cli_args.index("--client-profile")
        if index + 1 < len(cli_args):
            profile_name = cli_args[index + 1].strip().lower()
    if profile_name not in ("v24", "v25"):
        raise ValueError("client profile phải là v24 hoặc v25")
    auto_select_slot = os.environ.get("V24_AUTO_SELECT_SLOT")
    if "--auto-select-slot" in cli_args:
        index = cli_args.index("--auto-select-slot")
        if index + 1 < len(cli_args):
            auto_select_slot = cli_args[index + 1].strip()
    if auto_select_slot is not None and auto_select_slot != "":
        auto_select_slot = int(auto_select_slot)
    # Proxy/client smoke-test chỉ dùng các cổng >1024 nên có thể chạy không
    # elevated khi cần tái lập trong môi trường không có UAC desktop.
    skip_elevation = os.environ.get("V24_SKIP_ELEVATION", "").strip() == "1"
    if ctypes.windll.shell32.IsUserAnAdmin() == 0 and not skip_elevation:
        # UAC không đảm bảo truyền biến môi trường tùy chỉnh; truyền profile
        # thành tham số để phiên elevated chạy đúng client V25 thay vì rơi về
        # profile V24 mặc định.
        elevated_args = list(cli_args)
        if "--client-profile" not in elevated_args:
            elevated_args += ["--client-profile", profile_name]
        params = subprocess.list2cmdline(
            [os.path.abspath(__file__)] + elevated_args)
        ctypes.windll.shell32.ShellExecuteW(
            None, "runas", sys.executable, params, os.path.dirname(__file__), 1)
        return

    user = os.environ.get("V24_USER", "001100")
    password = os.environ.get("V24_PASS", "963963")
    ls_host = os.environ.get("V24_LS_HOST", "127.0.0.1")
    ls_port = int(os.environ.get("V24_LS_PORT", "1303"))
    proxy_port = int(os.environ.get("V24_PROXY_PORT", "13040"))
    gs_proxy_port = int(os.environ.get("V24_GS_PROXY_PORT", "13140"))
    gs_host = os.environ.get("V24_EXPECT_GS_HOST", "127.0.0.1")
    gs_port = int(os.environ.get("V24_EXPECT_GS_PORT", "1991"))
    protocol_mode = os.environ.get("V24_PROTOCOL_MODE", "native").strip().lower()
    if protocol_mode not in ("native", "legacy"):
        raise ValueError("V24_PROTOCOL_MODE phải là native hoặc legacy")
    stop = threading.Event()
    ready = threading.Event()
    state = {}
    gs_ready = threading.Event()
    gs_state = {}
    stage = None
    process = None
    capture = y.CaptureSession(LOG)
    try:
        profile = y.resolve_client_profile(profile_name)
        stage = y.prepare_s_cfg(profile, log)
        proxy_target = (
            y.run_transparent_proxy if protocol_mode == "native"
            else y.run_compat_proxy)
        proxy_kwargs = {
            "ready_event": ready,
            "stop_event": stop,
            "state": state,
            "capture": capture,
        }
        if protocol_mode == "native":
            # Đổi endpoint 0x8064 của LS sang proxy GS để capture được cả
            # chiều client↔GS; byte payload vẫn chuyển tiếp nguyên vẹn.
            proxy_kwargs["rewrite_gs_endpoint"] = (gs_host, gs_proxy_port)
        thread = threading.Thread(
            target=proxy_target,
            args=(proxy_port, ls_host, ls_port, log),
            kwargs=proxy_kwargs,
            daemon=True)
        thread.start()
        if not ready.wait(3) or state.get("error"):
            raise RuntimeError("proxy %s không start: %s" % (
                protocol_mode, state.get("error")))
        log("PROTOCOL_MODE=%s" % protocol_mode)

        if protocol_mode == "native":
            gs_thread = threading.Thread(
                target=y.run_transparent_proxy,
                args=(gs_proxy_port, gs_host, gs_port, log),
                kwargs={
                    "ready_event": gs_ready,
                    "stop_event": stop,
                    "state": gs_state,
                    "direction_prefix": "GS",
                    "capture": capture,
                    "inject_gs_login_user": user,
                    "auto_select_slot": auto_select_slot,
                },
                daemon=True)
            gs_thread.start()
            if not gs_ready.wait(3) or gs_state.get("error"):
                raise RuntimeError("proxy GS không start: %s" % gs_state.get("error"))
            log("GS_PROXY=%s:%d -> %s:%d" %
                (y.PROXY_HOST, gs_proxy_port, gs_host, gs_port))
            if auto_select_slot is not None:
                log("AUTO_SELECT_SLOT=%d (sau 4 frame 0x0011)" % auto_select_slot)

        env = dict(os.environ)
        env["LRCodePage"] = "1258"
        env["LRLCID"] = "1066"
        client_exe = profile["client_exe"]
        client_dir = profile["client_dir"]
        if not os.path.isfile(client_exe):
            raise FileNotFoundError("Thiếu client profile %s: %s" % (profile_name, client_exe))
        actual_hash = y.sha256_file(client_exe)
        if actual_hash != profile["sha256"]:
            raise RuntimeError(
                "YGOnline.exe profile %s khác hash đã map: %s" %
                (profile_name, actual_hash))
        log("CLIENT_PROFILE=%s EXE=%s SHA256=%s" %
            (profile_name, client_exe, actual_hash))
        args = [
            client_exe, y.PROXY_HOST, str(proxy_port),
            "0", "1000", user, password,
        ]
        process = subprocess.Popen(args, cwd=client_dir, env=env)
        log("CLIENT_PID=%d USER=%s PASSWORD=<redacted>" % (process.pid, user))
        for second in range(1, 31):
            time.sleep(1)
            if process.poll() is not None:
                log("CLIENT_EXIT_SECOND=%d CODE=%s" % (second, process.returncode))
                return 1
        log("CLIENT_ALIVE_30S=1")
        return 0
    finally:
        stop.set()
        if process is None or process.poll() is not None:
            y.cleanup_s_cfg(stage, log)


if __name__ == "__main__":
    raise SystemExit(main())
