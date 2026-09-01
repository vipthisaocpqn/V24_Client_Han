function GiftBox5000Point(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
local DrugTitle1 = GetTitleDrug(UserWorldId,1008001200)
local DrugTitle2 = GetTitleDrug(UserWorldId,1008001250)

		if weizs.Count<36 then 
			SendSysMsg(UserWorldId,"Câ?n 36 chô? trô?ng trong tu?i ?ô?!", 9) --- ki?m tra v? tr? c?n tr?ng
			return 
		end
		
		if Player.FLD_DiemNangDong < 5000 then
			SendSysMsg(UserWorldId,"CâÌn 5.000 Nãng Ðôòng!", 9)
			return
		end

	if DrugTitle1 == 1008001200 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000318,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1100003,VatPham,1,20000010,20000025,30000200,0,0,0,0,0,0,20) --Dây Song Ng?c + 10 / HSD 10
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,20) --Khuyên Ma Di?t + 10 / HSD 20
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,20) --Khuyên Ma Di?t + 10 / HSD 20
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000072,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang S?c
		local VatPham=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000072,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang S?c
	else
		SendSysMsg(UserWorldId,"Nhân vâ?t ch?a ki?ch hoa?t Hiê?p Kha?ch Lê?nh!", 7)
		return
	end
	UpUseItme(UserWorldId,site,1)
end
