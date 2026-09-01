function GoiDonate100k(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,96)
	if weizs.Count < 7 then 
		SendSysMsg(UserWorldId,"Tui do khong du 7 cho trong!", 10, "System")
		return 
	end
	if Player.Player_Level >= 130 then
		SendSysMsg(UserWorldId,"Nhân vâòt level 130 trõÒ lên không thêÒ sýÒ duòng", 9) --- ki?m tra v? tr? c?n tr?ng
		return
	end
	Player.FLD_MAXLEVEL=135
	SetPlayerLevel(UserWorldId,130)
	Player.ADD_ATK = 625;
	Player.ADD_DEF=625;
	Player.ADD_HP=625;
	Player.ADD_MP=50;
	Player.ADD_NT=225;
	Player.ADD_CX=225;
	Player.ADD_TCQV=61;
	Player.ADD_PNQV=61;
	SetPlayer_Wx(UserWorldId,80000)
	SendSysMsg(UserWorldId,"Nhâòn ðýõòc 80,000 VoÞ Huân!", 9)
	SetPlayer_ExpErience(UserWorldId,20000000)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0) 
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000542,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000689,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001135,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001182,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	UpUseItme(UserWorldId,site,1)
	UpGongFu(UserWorldId)
end