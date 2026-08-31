@echo off
rem ============================================================
rem  Bat packet client <-> LS cua ta (port 1303) — decode message loi
rem  CHUOT PHAI -> Run as administrator
rem ============================================================
chcp 65001 >nul
echo Dang xoa filter cu...
pktmon filter remove >nul 2>&1

echo Them filter port 1303 (LS login)...
pktmon filter add -p 1303 -t TCP

echo.
echo Bat dau capture vao C:\kr_capture.etl
pktmon start --capture --pkt-size 0 --file-name C:\kr_capture.etl --file-size 512
echo MA_CAPTURE=%ERRORLEVEL%

echo.
echo ============================================================
echo  CAPTURE DANG CHAY (port 1303).
echo  Chay launcher python -> Dang nhap -> cho client hien THONG BAO LOI
echo  (de dialog loi mo, KHONG bam OK) roi quay lai bam phim bat ki.
echo ============================================================
pause

pktmon stop
pktmon etl2pcap C:\kr_capture.etl --out C:\kr_capture.pcapng
echo Xong! C:\kr_capture.pcapng
pause >nul
