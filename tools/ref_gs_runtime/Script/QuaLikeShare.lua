function QuaLikeShare(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

		if Player.Player_Job > 13 then
			SendSysMsg(UserWorldId,"Nhan vat chua duoc ho tro", 10, "Msg")
			return
		end
		
		
		if weizs.Count<1 then 
			SendSysMsg(UserWorldId,"Khong du cho trong", 9) --- ki?m tra v? trí c?n tr?ng
			return 
		end
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000212,weiz909000003,1,2000000006,0,0,0,0,0,0,0,1,7)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000213,weiz909000003,1,2000000006,0,0,0,0,0,0,0,1,7) 
		UpUseItme(UserWorldId,site,1)
end