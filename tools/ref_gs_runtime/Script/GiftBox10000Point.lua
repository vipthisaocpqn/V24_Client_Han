function GiftBox10000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"Câ?n 36 chô? trô?ng trong tu?i ?ô?!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 10000 then
			SendSysMsg(UserWorldId,"Câ?n 10.000 N?ng ?ô?ng!", 9)
			return
		end
	if DrugTitle2 == 1008001250 then
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang S?c
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,VatPham,1,0,0,0,0,0,0,0,0,0,0)
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001054,VatPham,1,0,0,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000901,weiz909000003,20,0,0,0,0,0,0,0,0,0,0)
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,999000009,VatPham,1,0,0,0,0,0,0,0,0,0,0)
	else
		SendSysMsg(UserWorldId,"Nhân vâ?t ch?a ki?ch hoa?t Hiê?p Kha?ch Lê?nh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
