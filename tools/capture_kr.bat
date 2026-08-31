@echo off
rem ============================================================
rem  Bat packet game — theo IP server 42.96.13.210 (KHONG loc port)
rem  CHUOT PHAI -> Run as administrator
rem ============================================================
chcp 65001 >nul
echo Dang xoa filter cu...
pktmon filter remove >nul 2>&1

echo Dang them filter theo IP server (42.96.13.210)...
pktmon filter add -i 42.96.13.210

echo.
echo Dang bat dau capture vao C:\kr_capture.etl (toi da 512MB)
pktmon start --capture --pkt-size 0 --file-name C:\kr_capture.etl --file-size 512
echo MA_CAPTURE=%ERRORLEVEL%
pktmon status

echo.
echo ============================================================
echo  CAPTURE DANG CHAY (loc IP 42.96.13.210).
echo  Bay gio hay vao game: dang nhap, chon nhan vat, di lai,
echo  danh quai, chat... trong 3-5 phut.
echo  Sau do quay lai cua so nay bam phim bat ki de DUNG capture.
echo ============================================================
pause

pktmon stop
pktmon etl2pcap C:\kr_capture.etl --out C:\kr_capture.pcapng
echo.
echo Xong! File pcapng: C:\kr_capture.pcapng
echo Nhan phim bat ki de dong cua so nay.
pause >nul
