
function GoldenMoonCake(UserWorldId, ItmeId, site, number) -- Call Function 
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,96)
	if weizs.Count < 1 then 
		SendSysMsg(UserWorldId,"Tui do khong du cho trong!", 10, "System")
		return 
	end
	
	
	
	if Player.FLD_EVENT >= 2000 then
		SendSysMsg(UserWorldId,"Ban da su dung toi da 2000 Banh Trung Thu", 2, "System")-- 
		return
	end
	
		Player.FLD_EVENT=Player.FLD_EVENT+1
		local Msg = string.format("Hien da su dung [%s/2000] Vat pham", Player.FLD_EVENT)
		SendSysMsg(UserWorldId,Msg, 2, "System")-- 
		Player.CharacterExperience=Player.CharacterExperience + (Player.Player_Level * Player.Player_Level * 350);
		UpExp(UserWorldId)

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
	
	if Player.FLD_EVENT %50 == 0 then
		
			
			if nIndex == 1 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001063,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Trứng Sói Tinh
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
			AddItmeProp(UserWorldId,1008000072,VatPham,1,0,0,0,0,0,0,0,0,0,0) --- Bùa Trang Sức
			elseif nIndex == 6 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,10) --Khuyên Ma Diệt + 10 / HSD 10
			elseif nIndex == 7 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000003,VatPham,1,30000010,80000003,10000030,0,0,0,0,0,0,10) -- Khuyên Phá Hủy +10 / HSD 10
			elseif nIndex == 8 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000004,VatPham,1,30000010,80000003,20000030,0,0,0,0,0,0,10) --Khuyên Bảo Vệ + 10 / HSD 10
			elseif nIndex == 9 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100001,VatPham,1,20000010,20000030,30000300,0,0,0,0,0,0,10) --Dây Thiên Chi + 10 / HSD 10
			elseif nIndex == 10 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100002,VatPham,1,20000010,20000025,30000250,0,0,0,0,0,0,10) --Dây Lục Ngọc + 10 / HSD 10
			elseif nIndex == 11 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100003,VatPham,1,20000010,20000025,30000200,0,0,0,0,0,0,10) --Dây Song Ngọc + 10 / HSD 10
			elseif nIndex == 12 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002385,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Mèo PK
			elseif nIndex == 13 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002410,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Mèo Luyện Cấp
			elseif nIndex == 14 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008002410,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Pill Kẹo Luyện Cấp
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
			AddItmeProp(UserWorldId,item,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- Thẻ Võ Huân
			elseif nIndex == 19 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- Kẹo Sô Cô La
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- Kẹo Sô Cô La
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000000627,VatPham,1,0,0,0,0,0,0,0,0,0,0)-- Kẹo Sô Cô La
			elseif nIndex == 20 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1008000071,VatPham,1,0,0,0,0,0,0,0,0,0,0) -- PVP 20%
			elseif nIndex == 21 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001,VatPham,1,30000010,80000003,70000003,0,0,0,0,0,0,1) --Khuyên Ma Diệt + 10 / HSD 1
			elseif nIndex == 22 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000003,VatPham,1,30000010,80000003,10000030,0,0,0,0,0,0,1) -- Khuyên Phá Hủy +10 / HSD 1
			elseif nIndex == 23 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000004,VatPham,1,30000010,80000003,20000030,0,0,0,0,0,0,1) --Khuyên Bảo Vệ + 10 / HSD 1
			elseif nIndex == 24 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100001,VatPham,1,20000010,20000030,30000300,0,0,0,0,0,0,1) --Dây Thiên Chi + 10 / HSD 1
			elseif nIndex == 25 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100002,VatPham,1,20000010,20000025,30000250,0,0,0,0,0,0,1) --Dây Lục Ngọc + 10 / HSD 1
			elseif nIndex == 26 then
			local VatPham=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1100003,VatPham,1,20000010,20000025,30000200,0,0,0,0,0,0,1) --Dây Song Ngọc + 10 / HSD 1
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
	end
	if Player.FLD_EVENT == 2000 then
		local Msg1 = string.format("%s su dung 2000 Banh Trung Thu nhan duoc Trung Long Than", Player.UserName)
		local Msg2 = string.format("%s su dung 2000 Banh Trung Thu nhan duoc Tui Phuong Hoang", Player.UserName)
		local Msg3 = string.format("%s su dung 2000 Banh Trung Thu nhan duoc Tui Huyen Vu", Player.UserName)
		local Prize=math.random(1,2);
		if Prize == 1 then
			local weiz909000003=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001064,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
			SendNoticeMsg(Msg1,1)
		elseif Prize == 2 then
			local weiz909000003=GetPackage(UserWorldId) 
			AddItmeProp(UserWorldId,1000001177,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
			SendNoticeMsg(Msg2,1)
		-- elseif Prize == 3 then
			-- local weiz909000003=GetPackage(UserWorldId) 
			-- AddItmeProp(UserWorldId,1000001181,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
			-- SendNoticeMsg(Msg3,1)
		end
	end
	
	UpUseItme(UserWorldId,site,1)
end


 