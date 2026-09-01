function GiftBox1000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"CâÌn 36 chôÞ trôìng trong tuìi ðôÌ!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 1000 then
			SendSysMsg(UserWorldId,"CâÌn 1.000 Nãng Ðôòng!", 9)
			return
		end

	if DrugTitle1 == 1008001200 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000542,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	else
		SendSysMsg(UserWorldId,"Nhân vâòt chýa kiìch hoaòt Hiêòp Khaìch Lêònh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
