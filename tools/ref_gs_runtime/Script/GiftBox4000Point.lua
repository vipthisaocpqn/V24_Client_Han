function GiftBox4000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"Câ?n 36 chô? trô?ng trong tu?i ?ô?!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 4000 then
			SendSysMsg(UserWorldId,"CâÌn 4.000 Nãng Ðôòng!", 9)
			return
		end

	if DrugTitle1 == 1008001200 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000009,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000113,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000113,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000116,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000116,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	elseif DrugTitle2 == 1008001250 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001021,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001814,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	else
		SendSysMsg(UserWorldId,"Nhân vâ?t ch?a ki?ch hoa?t Hiê?p Kha?ch Lê?nh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
