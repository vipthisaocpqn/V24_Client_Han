@echo off
rem ============================================================
rem  Bat TOAN BO TCP (khong loc) — de thay client noi di dau
rem  CHUOT PHAI -> Run as administrator
rem ============================================================
chcp 65001 >nul
echo Dang xoa filter cu...
pktmon filter remove >nul 2>&1

echo Khong them filter — bat TOAN BO traffic.
echo (file gioi han 512MB, du cho 3-5 phut)

echo.
echo Dang bat dau capture vao C:\kr_capture.etl
pktmon start --capture --pkt-size 0 --file-name C:\kr_capture.etl --file-size 512
echo MA_CAPTURE=%ERRORLEVEL%
pktmon status

echo.
echo ============================================================
echo  CAPTURE DANG CHAY (tat ca TCP).
echo  Bay gio: mo YulgangLogin.exe -> dang nhap -> client mo
echo  (du client vao game hay loi deu duoc, cu de 1-2 phut)
echo  Sau do quay lai cua so nay bam phim bat ki de DUNG capture.
echo ============================================================
pause

pktmon stop
pktmon etl2pcap C:\kr_capture.etl --out C:\kr_capture.pcapng
echo.
echo Xong! File pcapng: C:\kr_capture.pcapng
echo Nhan phim bat ki de dong cua so nay.
pause >nul
