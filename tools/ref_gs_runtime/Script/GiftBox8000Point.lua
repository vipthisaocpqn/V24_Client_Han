function GiftBox8000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"Câ?n 36 chô? trô?ng trong tu?i ?ô?!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 8000 then
			SendSysMsg(UserWorldId,"Câ?n 8.000 N?ng ?ô?ng!", 9)
			return
		end
	if DrugTitle2 == 1008001250 then
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000072,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang S?c
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo Luy?n C?p
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo Luy?n C?p
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo Luy?n C?p
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001111,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo Luy?n C?p
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001112,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo PK
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001112,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo PK
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001112,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo PK
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001112,VatPham,1,0,0,0,0,0,0,0,0,1,0) -- Pill Mèo PK
	else
		SendSysMsg(UserWorldId,"Nhân vâ?t ch?a ki?ch hoa?t Hiê?p Kha?ch Lê?nh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
