# -*- coding: utf-8 -*-
"""Patch thứ tự args launch client theo hợp đồng RE đã xác minh:
YGOnline.exe <ip> <port> 0 1000 <user> <pass>
(sscanf 9%s @VA 0x6E68B1, format @0xED467C; token5 = username — khớp loginID log)"""
import io

P = r"d:\V24 cu\Truyen_ky\V24_China\tools\ygame_launcher.py"
s = io.open(P, encoding="utf-8").read()

bad_args = 'args_str = "%s %d %s %s 0 1000" % (host, proxy_port if var_proxy.get() else real_port, user, passw)'
good_args = ('args_str = "%s %d 0 1000 %s %s" % (host, proxy_port if var_proxy.get() else real_port, user, passw)'
             '  # RE: sscanf 9%s @VA0x6E68B1 token5=user (loginID)')
bad_pop = ('[CLIENT_EXE, host, str(proxy_port if var_proxy.get() else real_port),\n'
           '                     user, passw, "0", "1000"],')
good_pop = ('[CLIENT_EXE, host, str(proxy_port if var_proxy.get() else real_port),\n'
            '                     "0", "1000", user, passw],')
bad_cmt = "# YGOnline.exe <ip> <port> <user> <pass> 0 1000"
good_cmt = "# YGOnline.exe <ip> <port> 0 1000 <user> <pass>  (hop dong RE — xem GM_TOOL_LEDGER)"

n1 = s.count(bad_args)
n2 = s.count(bad_pop)
n3 = s.count(bad_cmt)
s = s.replace(bad_args, good_args).replace(bad_pop, good_pop).replace(bad_cmt, good_cmt)
io.open(P, "w", encoding="utf-8", newline="").write(s)
print("replaced args_str=%d popen=%d comment=%d" % (n1, n2, n3))