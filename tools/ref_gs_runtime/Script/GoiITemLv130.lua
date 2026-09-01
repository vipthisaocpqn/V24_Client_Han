function Open999000689(UserWorldId, ItmeId, site, number)
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
	local VatPhamID = 100000000 * Player.Player_Job;
	if Player.Player_Job == 6 then
		 VatPhamID= 100000000 * (Player.Player_Job+1);
	elseif  Player.Player_Job == 7 then
		 VatPhamID= 100000000 * (Player.Player_Job+1);
	elseif  Player.Player_Job == 8 then
		 VatPhamID= 100000000 * 1;
	elseif  Player.Player_Job == 9 then
		 VatPhamID= 100000000 * 2;
	elseif  Player.Player_Job == 10 then
		 VatPhamID= 100000000 * (Player.Player_Job-1);
	elseif  Player.Player_Job == 11 then
		 VatPhamID= 100000000 * (Player.Player_Job-7);
	elseif  Player.Player_Job == 12 then
		 VatPhamID= 100000000 * (Player.Player_Job-9);
	elseif  Player.Player_Job == 13 then
		 VatPhamID= 100000000 * (Player.Player_Job-8);
	end
	local IsVuKhi= VatPhamID+200321;
	local IsTrangPhuc = VatPhamID +303032;
	local IsGiapTay= VatPhamID +503032;
	local IsGiay = VatPhamID+803032
	local IsAoGiap = VatPhamID+403033
	
	local IsVuKhiHero= VatPhamID+200361;
	local IsTrangPhucHero = VatPhamID +303072;
	local IsGiapTayHero =  VatPhamID +503072;
	local IsGiayHero =  VatPhamID +803072;
	local IsAoGiapHero = VatPhamID+403073;
	
	if Player.Player_Level < 35 then 
		SendSysMsg(UserWorldId,"Yêu câÌu level 35 & Gia Nhâòp Thêì Lýòc", 10, "TIP")
		return 
		
	elseif Player.Player_Job_Leve < 2 then 
		SendSysMsg(UserWorldId,"Baòn câÌn Gia Nhâòp Thêì Lýòc", 10, "TIP")
		SendSysMsg(UserWorldId,"HaÞy ðêìn Môn ChuÒ ðêÒ Thãng Chýìc", 10, "TIP")
		return 
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tuìi ÐôÌ Không ÐuÒ ChôÞ Trôìng", 9,"TIP")
		return 
	end
	if Player.Player_Job < 8 and Player.Player_Job ~= 6 and  Player.Player_Job ~=4 then
			AddItmeProp(UserWorldId,IsVuKhi,weizs[0],1,1010001710,70000035,70000035,70000035,70000035,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsGiay,weizs[1],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--chan--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[2],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[3],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsTrangPhuc,weizs[4],1,1020001710,110000090,110000090,110000090,110000090,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsAoGiap,weizs[5],1,20000010,110000090,110000090,0,0,0,0,0,1,0)
	elseif Player.Player_Job ==4 then
			AddItmeProp(UserWorldId,IsVuKhi,weizs[0],1,1010001710,80000002,80000002,80000002,80000002,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsGiay,weizs[1],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--chan--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[2],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[3],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsTrangPhuc,weizs[4],1,1020001710,110000090,110000090,110000090,110000090,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsAoGiap,weizs[5],1,20000010,110000090,110000090,0,0,0,0,0,1,0)
	elseif Player.Player_Job ==6 then
			AddItmeProp(UserWorldId,IsVuKhi,weizs[0],1,1010001710,80000002,80000002,80000002,80000002,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsGiay,weizs[1],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--chan--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[2],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[3],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsTrangPhuc,weizs[4],1,1020001710,110000090,110000090,110000090,110000090,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsAoGiap,weizs[5],1,20000010,110000090,110000090,0,0,0,0,0,1,0)
	elseif Player.Player_Job >=8 and Player.Player_Job ~=10 then
			AddItmeProp(UserWorldId,IsVuKhiHero,weizs[0],1,1010001710,70000035,70000035,70000035,70000035,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsGiapTayHero,weizs[1],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--chan--
			AddItmeProp(UserWorldId,IsGiapTayHero,weizs[2],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsGiayHero,weizs[3],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsTrangPhucHero,weizs[4],1,1020001710,110000090,110000090,110000090,110000090,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsAoGiapHero,weizs[5],1,20000010,110000090,110000090,0,0,0,0,0,1,0)
	elseif Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,IsVuKhi,weizs[0],1,1010001710,70000035,70000035,70000035,70000035,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsGiay,weizs[1],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--chan--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[2],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsGiapTay,weizs[3],1,20000010,110000090,110000090,110000090,110000090,0,0,0,1,0)--tay--
			AddItmeProp(UserWorldId,IsTrangPhuc,weizs[4],1,1020001710,110000090,110000090,110000090,110000090,0,0,0,1,0)
			AddItmeProp(UserWorldId,IsAoGiap,weizs[5],1,20000010,110000090,110000090,0,0,0,0,0,1,0)
	end
	UpUseItme(UserWorldId,site,1)
end