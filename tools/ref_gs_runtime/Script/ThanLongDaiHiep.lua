function ThanLongDaiHiep(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,96)
	if weizs.Count < 7 then 
		SendSysMsg(UserWorldId,"Tui do khong du 7 cho trong!", 10, "System")
		return 
	end
	
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000312,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008001135,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1600101,weiz909000003,1,0,0,0,0,0,0,0,0,0,7)
	UpUseItme(UserWorldId,site,1)
	UpGongFu(UserWorldId)
end