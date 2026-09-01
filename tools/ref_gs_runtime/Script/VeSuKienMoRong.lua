function SuKienMoRong(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	local weiz1=GetPakItemNum(UserWorldId,999000055,50)
	if weiz1==-1 then 
		SendSysMsg(UserWorldId,"Ban khong du 50 Banh Dau Xanh", 10, "Event")
		return 
	end	
	
	local weiz2=GetPakItemNum(UserWorldId,999000056,50)
	if weiz2==-1 then 
		SendSysMsg(UserWorldId,"Ban khong du 50 Banh Thap Cam", 10, "Event")
		return 
	end
	
	if Player.FLD_EVENT < 50 then
		SendSysMsg(UserWorldId,"Ban phai su dung it nhat 50 Banh Hoang Kim", 10, "Event")
		return
	end
	
	local i = 0;
		local nAdd = 0; 
		local nRand = 0;
		local nIndex = 0;
		local nRand = math.random(1,35000);
		local tbRate = {1000,1000,1000,1000,1000,1000,1000,1000,1000,1000,
		1000,1000,1000,1000,1000,1000,1000,1000,1000,1000,
		1000,1000,1000,1000,1000,1000,1000,1000,1000,1000,
		1000,1000,1000,1000,1000}; -- 
		
		for i = 1, 35 do 
		nAdd = nAdd + tbRate[i];
			if nAdd > nRand then
				nIndex = i;
				break;
			end
		end
	
		if nIndex == 1 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001063,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Tr?ng Sói Tinh
			elseif nIndex == 2 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008001057,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Bùa VK > 10
			elseif nIndex == 3 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008001058,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Bùa TB > 10
			elseif nIndex == 4 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000136,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- PVP 25%
			elseif nIndex == 5 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000072,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang S?c
			elseif nIndex == 6 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,10) --Khuyên Ma Di?t + 10 / HSD 10
			elseif nIndex == 7 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000003,VatPham,1,30000010,80000003,10000030,0,0,0,0,0,0,10) -- Khuyên Phá H?y +10 / HSD 10
			elseif nIndex == 8 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000004,VatPham,1,30000010,80000003,20000030,0,0,0,0,0,0,10) --Khuyên B?o V? + 10 / HSD 10
			elseif nIndex == 9 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100001,VatPham,1,20000010,20000030,30000300,0,0,0,0,0,0,10) --Dây Thiên Chi + 10 / HSD 10
			elseif nIndex == 10 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100002,VatPham,1,20000010,20000025,30000250,0,0,0,0,0,0,10) --Dây L?c Ng?c + 10 / HSD 10
			elseif nIndex == 11 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100003,VatPham,1,20000010,20000025,30000200,0,0,0,0,0,0,10) --Dây Song Ng?c + 10 / HSD 10
			elseif nIndex == 12 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002385,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Mèo PK
			elseif nIndex == 13 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002410,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Mèo Luy?n C?p
			elseif nIndex == 14 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002410,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill K?o Luy?n C?p
			elseif nIndex == 15 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008001112,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Mèo PK
			elseif nIndex == 16 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000113,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Bùa  1 - 3 VK
			elseif nIndex == 17 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000116,VatPham,1008000116,0,0,0,0,0,0,0,0,0,0) -- Bùa 1 - 3 TB
			elseif nIndex == 18 then
			local VatPham=GetPackage(UserWorldId) 
			local item=math.random(1000000286,1000000289);
			AddItmeProp(UserWorldId,item,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Th? Võ Huân
			elseif nIndex == 19 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- K?o Sô Cô La
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- K?o Sô Cô La
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- K?o Sô Cô La
			elseif nIndex == 20 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000071,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- PVP 20%
			elseif nIndex == 21 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,1) --Khuyên Ma Di?t + 10 / HSD 1
			elseif nIndex == 22 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000003,VatPham,1,30000010,80000003,10000030,0,0,0,0,0,0,1) -- Khuyên Phá H?y +10 / HSD 1
			elseif nIndex == 23 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000004,VatPham,1,30000010,80000003,20000030,0,0,0,0,0,0,1) --Khuyên B?o V? + 10 / HSD 1
			elseif nIndex == 24 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100001,VatPham,1,20000010,20000030,30000300,0,0,0,0,0,0,1) --Dây Thiên Chi + 10 / HSD 1
			elseif nIndex == 25 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100002,VatPham,1,20000010,20000025,30000250,0,0,0,0,0,0,1) --Dây L?c Ng?c + 10 / HSD 1
			elseif nIndex == 26 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100003,VatPham,1,20000010,20000025,30000200,0,0,0,0,0,0,1) --Dây Song Ng?c + 10 / HSD 1
			elseif nIndex == 27 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000023,VatPham,1,700029,0,0,0,0,0,0,0,0,0) -- CLVC 29%
			elseif nIndex == 28 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000023,VatPham,1,700030,0,0,0,0,0,0,0,0,0) -- CLVC 30%
			elseif nIndex == 29 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000023,VatPham,1,700031,0,0,0,0,0,0,0,0,0) -- CLVC 31%
			elseif nIndex == 30 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,1100079,0,0,0,0,0,0,0,0,0) -- ULPT 79
			elseif nIndex == 31 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,1100080,0,0,0,0,0,0,0,0,0) -- ULPT 80
			elseif nIndex == 32 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,1100085,0,0,0,0,0,0,0,0,0) -- ULPT 85
			elseif nIndex == 33 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,200010,0,0,0,0,0,0,0,0,0) -- PT 10
			elseif nIndex == 34 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,200011,0,0,0,0,0,0,0,0,0) -- PT 11
			elseif nIndex == 35 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,800000024,VatPham,1,200012,0,0,0,0,0,0,0,0,0) -- PT 12
			end
	
	local BanhHoangKim=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,999000057,BanhHoangKim,50,0,0,0,0,0,0,0,0,0,0)
	UpUseItme(UserWorldId,site,1)
	UpUseItme(UserWorldId,weiz1,50)
	UpUseItme(UserWorldId,weiz2,50)
end