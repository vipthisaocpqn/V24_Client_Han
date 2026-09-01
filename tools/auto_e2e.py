# -*- coding: utf-8 -*-
"""Smoke test runtime không UI cho launcher V24.

Yêu cầu LS/GS/SQL đã chạy. Credential chỉ đọc từ biến môi trường V24_USER/V24_PASS.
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
    if ctypes.windll.shell32.IsUserAnAdmin() == 0:
        params = subprocess.list2cmdline([os.path.abspath(__file__)])
        ctypes.windll.shell32.ShellExecuteW(
            None, "runas", sys.executable, params, os.path.dirname(__file__), 1)
        return

    user = os.environ.get("V24_USER", "001100")
    password = os.environ.get("V24_PASS", "963963")
    ls_host = os.environ.get("V24_LS_HOST", "127.0.0.1")
    ls_port = int(os.environ.get("V24_LS_PORT", "1303"))
    proxy_port = int(os.environ.get("V24_PROXY_PORT", "13040"))
    protocol_mode = os.environ.get("V24_PROTOCOL_MODE", "native").strip().lower()
    if protocol_mode not in ("native", "legacy"):
        raise ValueError("V24_PROTOCOL_MODE phải là native hoặc legacy")
    stop = threading.Event()
    ready = threading.Event()
    state = {}
    stage = None
    process = None
    try:
        stage = y.prepare_s_cfg(log)
        proxy_target = (
            y.run_transparent_proxy if protocol_mode == "native"
            else y.run_compat_proxy)
        thread = threading.Thread(
            target=proxy_target,
            args=(proxy_port, ls_host, ls_port, log),
            kwargs={"ready_event": ready, "stop_event": stop, "state": state},
            daemon=True)
        thread.start()
        if not ready.wait(3) or state.get("error"):
            raise RuntimeError("proxy %s không start: %s" % (
                protocol_mode, state.get("error")))
        log("PROTOCOL_MODE=%s" % protocol_mode)

        env = dict(os.environ)
        env["LRCodePage"] = "1258"
        env["LRLCID"] = "1066"
        args = [
            y.CLIENT_EXE, y.PROXY_HOST, str(proxy_port),
            "0", "1000", user, password,
        ]
        process = subprocess.Popen(args, cwd=y.CLIENT_DIR, env=env)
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
