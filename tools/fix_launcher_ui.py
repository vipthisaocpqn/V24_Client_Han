# -*- coding: utf-8 -*-
"""Sua launcher UI (atomic, verify truoc khi ghi):
1. Nut Dang nhap LEN TREN — tao som + pack ngay sau form nhap (truoc 2 khung log)
   (dung lambda de do_login duoc resolve luc click, khong phai luc tao nut)
2. Luu user/pass/LS vao launcher_state.ini khi Dang nhap; tu dien lan sau
3. Checkbutton "Ghi nho mat khau" (mac dinh bat)
"""
import io

P = r"d:\V24 cu\Truyen_ky\V24_China\tools\ygame_launcher.py"
s = io.open(P, encoding="utf-8").read()
orig = s

# --- 1. STATE_INI path ---
if "STATE_INI" not in s:
    old = 'APP_TITLE = "V24 — Launcher đăng nhập"'
    assert old in s
    s = s.replace(old, old + "\n"
                  'STATE_INI = os.path.join(os.path.dirname(os.path.abspath(__file__)), "launcher_state.ini")', 1)
    print("+ STATE_INI")

# --- 2. ham load/save state — chen TRUOC "def plog" ---
LOADFN = '''    def load_saved_state():
        """Đọc user/pass/LS đã lưu từ lần trước — tự điền ô input."""
        try:
            if not os.path.isfile(STATE_INI):
                return
            saved = {}
            with open(STATE_INI, encoding="utf-8") as f:
                for line in f:
                    if "=" in line:
                        k, v = line.split("=", 1)
                        saved[k.strip()] = v.strip()
            if saved.get("user"):
                e_user.insert(0, saved["user"])
            if saved.get("pass") and saved.get("remember") == "1":
                e_pass.insert(0, saved["pass"])
            if saved.get("ls"):
                e_ls.delete(0, "end")
                e_ls.insert(0, saved["ls"])
        except Exception:
            pass

    def save_saved_state(user, passw, ls_hostport, remember):
        """Ghi lại thông tin đăng nhập (mật khẩu chỉ lưu khi remember bật)."""
        try:
            with open(STATE_INI, "w", encoding="utf-8") as f:
                f.write("user=%s\\n" % user)
                f.write("pass=%s\\n" % (passw if remember else ""))
                f.write("ls=%s\\n" % ls_hostport)
                f.write("remember=%d\\n" % (1 if remember else 0))
        except Exception:
            pass

'''
if "def load_saved_state" not in s:
    assert "    def plog(msg):" in s
    s = s.replace("    def plog(msg):", LOADFN + "    def plog(msg):", 1)
    print("+ load/save state fns")

# --- 3. xoa "login_button = None" ---
old = "    login_button = None\n\n    def set_button_enabled(enabled):"
if old in s:
    s = s.replace(old, "    def set_button_enabled(enabled):", 1)
    print("- login_button = None (bo)")

# --- 4. checkbox ghi nho (row 5), dời cb_proxy xuong row 6, TAO NUT SOM ngay sau ---
old_cb = '''    cb_proxy = ttk.Checkbutton(
        frm,
        text="Ghi hex chi tiết (credential luôn được che)",
        variable=var_verbose)
    cb_proxy.grid(row=5, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    proxy_log_box = tk.Text(root, height=13, state="disabled", fg="#0659b7")'''
new_cb = '''    var_remember = tk.BooleanVar(value=True)
    cb_remember = ttk.Checkbutton(
        frm,
        text="Ghi nhớ mật khẩu",
        variable=var_remember)
    cb_remember.grid(row=5, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    cb_proxy = ttk.Checkbutton(
        frm,
        text="Ghi hex chi tiết (credential luôn được che)",
        variable=var_verbose)
    cb_proxy.grid(row=6, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    # Nút Đăng nhập LÊN TRÊN — tạo sớm (lambda resolve do_login lúc click),
    # pack ngay dưới form nhập nên luôn thấy không phải kéo giãn khung.
    login_button = ttk.Button(root, text="Đăng nhập", command=lambda: do_login())
    login_button.pack(pady=6)
    proxy_log_box = tk.Text(root, height=13, state="disabled", fg="#0659b7")'''
assert old_cb in s, "khong thay khoi cb_proxy!"
s = s.replace(old_cb, new_cb, 1)
print("+ checkbox ghi nhớ + nút Đăng nhập lên trên")

# --- 5. xóa nút tạo cũ ở dưới ---
old_btn = '''    login_button = ttk.Button(root, text="Đăng nhập", command=do_login)
    login_button.pack(pady=6)
'''
if old_btn in s:
    s = s.replace(old_btn, "", 1)
    print("- nút tạo cũ (cuối) bỏ")

# --- 6. gọi load_saved_state trước mainloop ---
old_ml = '''    if os.environ.get("V24_AUTO_LOGIN") == "1":'''
if "load_saved_state()" not in s.split("def load_saved_state")[1].split("def save_saved_state")[0]:
    pass  # chỉ check khai báo
s = s.replace(old_ml, '''    load_saved_state()
    if os.environ.get("V24_AUTO_LOGIN") == "1":''', 1)
print("+ load_saved_state() trước auto-login")

# --- 7. save trong do_login (sau khi validate pass) ---
old_v = '''        set_button_enabled(False)
        threading.Thread(
            target=login_worker,'''
if "save_saved_state(user" not in s:
    assert old_v in s
    s = s.replace(old_v, '''        save_saved_state(user, passw, "%s:%s" % (host, real_port), var_remember.get())
        set_button_enabled(False)
        threading.Thread(
            target=login_worker,''', 1)
    print("+ save_saved_state trong do_login")

assert s != orig
io.open(P, "w", encoding="utf-8", newline="").write(s)
print("GHI OK")