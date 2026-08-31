import ctypes
import os
import subprocess
import sys
import time

import ygame_launcher as y

LOG_ROOT = os.path.dirname(sys.executable) if getattr(sys, "frozen", False) else os.path.dirname(__file__)
LOG = os.path.join(LOG_ROOT, "auto_e2e.log")


def log(text):
    with open(LOG, "a", encoding="utf-8") as f:
        f.write(text + "\n")


def main():
    if ctypes.windll.shell32.IsUserAnAdmin() == 0:
        params = '"%s"' % os.path.abspath(__file__)
        ctypes.windll.shell32.ShellExecuteW(None, "runas", sys.executable, params, os.path.dirname(__file__), 1)
        return

    user = os.environ.get("V24_USER", "001100")
    password = os.environ.get("V24_PASS", "963963")
    c = y.LsClient("127.0.0.1", 1303, log)
    c.connect()
    c.send_login(user, password)
    login = c.recv_packet()
    log("LOGIN_REPLY=" + login.hex(" "))
    c.request_version()
    c.recv_packet()
    c.request_serverlist()
    c.recv_packet()
    c.select_server(0, 0)
    endpoint = c.parse_gs_endpoint(c.recv_packet())
    log("GS_ENDPOINT=%r" % (endpoint,))
    # Client gốc được capture dùng LS port 8688; local LS dùng 1303.
    # Cầu nối này giữ nguyên binary client và chỉ đổi transport port.
    import threading
    threading.Thread(target=y.run_proxy, args=(8688, "127.0.0.1", 1303, log), daemon=True).start()
    time.sleep(0.5)
    args = [y.CLIENT_EXE, "127.0.0.1", "8688", user, password, "0", "1000"]
    env = dict(os.environ)
    env["LRCodePage"] = "1258"
    env["LRLCID"] = "1066"
    proc = subprocess.Popen(args, cwd=y.CLIENT_ROOT, env=env)
    log("CLIENT_PID=%d" % proc.pid)
    log("FONT_INJECT=%s" % y.inject_dll(proc.pid, os.path.join(y.CLIENT_DIR, "font.dll")))
    time.sleep(15)
    log("CLIENT_EXIT=%r" % proc.poll())


if __name__ == "__main__":
    main()
