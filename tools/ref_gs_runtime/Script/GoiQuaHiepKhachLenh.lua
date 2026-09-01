function HiepKhachLenh(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"CâÌn 36 chôÞ trôìng trong tuìi ðôÌ!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end

	if DrugTitle1 == 1008001200 then
		if Player.Player_Level < 80 then
			-- Add thãng câìp õÒ ðây
			SetPlayerLevel(UserWorldId,80)
			SetPlayer_ExpErience(UserWorldId,20000000)
		end
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000549,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001187,weiz909000003,1,0,0,0,0,0,0,0,0,0,7)
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Sex== 1 then --neu la nam
			AddItmeProp(UserWorldId,16900006,weiz909000003,1,0,80000001,80000001,80000001,80000001,0,0,0,1,7)
			else
			AddItmeProp(UserWorldId,26900005,weiz909000003,1,0,80000001,80000001,80000001,80000001,0,0,0,1,7)
		end
		
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001418,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001419,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001420,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001421,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001422,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001423,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		SendSysMsg(UserWorldId,"Thiêìu Niên Tân Tuì!", 7)
	elseif DrugTitle2 == 1008001250 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001419,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001421,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001423,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001425,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001427,weiz909000003,1,0,0,0,0,0,0,0,0,0,30)
		SendSysMsg(UserWorldId,"VoÞ Lâm Tân Tuì", 7)
	else
		SendSysMsg(UserWorldId,"Nhân vâòt chýa kiìch hoaòt Hiêòp Khaìch Lêònh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
