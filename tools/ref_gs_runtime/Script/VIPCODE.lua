function VIPCODE(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

		if Player.Player_Job > 13 then
				SendSysMsg(UserWorldId,"Nhan vat chua duoc ho tro", 10, "Msg")
			return
		end
		
		
		if weizs.Count<20 then 
			SendSysMsg(UserWorldId,"Khong du cho trong", 9) --- ki?m tra v? trí c?n tr?ng
			return 
		end
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000324,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId)
		AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId)
		AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId)
		AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId)
		AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId)
		AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001575,weiz909000003,1,0,0,0,0,0,0,0,0,1,10)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001575,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001021,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001021,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001021,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000243,weiz909000003,1,0,0,0,0,0,0,0,0,1,10) 
		UpUseItme(UserWorldId,site,1)
end