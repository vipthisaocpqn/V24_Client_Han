function GiftBox2000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"Câ?n 36 chô? trô?ng trong tu?i ?ô?!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 2000 then
			SendSysMsg(UserWorldId,"CâÌn 2.000 Nãng Ðôòng!", 9)
			return
		end

	if DrugTitle1 == 1008001200 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001026,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	elseif DrugTitle2 == 1008001250 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000194,weiz909000003,1,2000000003,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001188,weiz909000003,1,0,0,0,0,0,0,0,0,0,7)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000212,weiz909000003,1,2000000003,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000213,weiz909000003,1,2000000003,0,0,0,0,0,0,0,1,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001112,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	else
		SendSysMsg(UserWorldId,"Nhân vâ?t ch?a ki?ch hoa?t Hiê?p Kha?ch Lê?nh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
