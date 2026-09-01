function BANGTHANG(UserWorldId, ItmeId, site, number)  --999000003
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

		if Player.Player_Job > 13 then
				SendSysMsg(UserWorldId,"Nhan vat chua duoc ho tro", 10, "Msg")
			return
		end
		
		
		if weizs.Count<5 then 
			SendSysMsg(UserWorldId,"Khong du cho trong", 9) --- ki?m tra v? trÃ­ c?n tr?ng
			return 
		end
		SetPlayer_Wx(UserWorldId,30000)
		SendSysMsg(UserWorldId,"Nhâ?n ????c 30,000 Vo? Huân!", 9)
		Player.Player_Coin=Player.Player_Coin+150
		local weiz909000003=GetPackage(UserWorldId) 
		AddItme(UserWorldId,1000001504,weiz909000003,150)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000388,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000388,weiz909000003,1,0,0,0,0,0,0,0,0,1,0) 
		
		if Player.GangOfficeLevel == 6 then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000811,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000811,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000811,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000811,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000811,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000691,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000691,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000691,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000691,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000691,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
		end
		
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		-- local weiz909000003=GetPackage(UserWorldId)
		-- AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		-- local weiz909000003=GetPackage(UserWorldId)
		-- AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		-- local weiz909000003=GetPackage(UserWorldId)
		-- AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		-- local weiz909000003=GetPackage(UserWorldId)
		-- AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		-- local weiz909000003=GetPackage(UserWorldId)
		-- AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008001021,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,3)
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,3) 
		UpUseItme(UserWorldId,site,1)
end