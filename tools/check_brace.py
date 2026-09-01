# -*- coding: utf-8 -*-
"""Kiem tra can bang brace trong Player.cs va tim dong lech."""
import io

P = r"d:\V24 cu\Truyen_ky\V24_China\LS\loginServer\Player.cs"
lines = io.open(P, encoding="utf-8").read().split("\n")
bal = 0
for i, l in enumerate(lines, 1):
    # bo qua chuỗi và comment đơn giản (không xử lý string literal có brace — chấp nhận sai số)
    for ch in l:
        if ch == "{":
            bal += 1
        elif ch == "}":
            bal -= 1
    if i % 50 == 0:
        print("L%d bal=%d" % (i, bal))
print("FINAL bal =", bal, "| lines =", len(lines))
# in bal theo từng hàm public
bal2 = 0
for i, l in enumerate(lines, 1):
    for ch in l:
        if ch == "{":
            bal2 += 1
        elif ch == "}":
            bal2 -= 1
    if "public byte[]" in l or "public void" in l:
        print("L%d bal_truoc_ham=%d  %s" % (i, bal2, l.strip()[:60]))