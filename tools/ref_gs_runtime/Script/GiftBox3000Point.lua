function GiftBox3000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<1 then 
			SendSysMsg(UserWorldId,"CâÌn 1 ChôÞ Trôìng Trong Tuìi ÐôÌ!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 3000 then
			SendSysMsg(UserWorldId,"CâÌn 3.000 Nãng Ðôòng!", 9)
			return
		end

	if DrugTitle1 == 1008001200 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000544,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		SetPlayer_Wx(UserWorldId,150000)
		SendSysMsg(UserWorldId,"Nhâòn ðýõòc 150.000 VoÞ Huân!", 9)
		
	else
		SendSysMsg(UserWorldId,"Nhân vâòt chýa kiìch hoaòt Hiêòp Khaìch Lêònh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
