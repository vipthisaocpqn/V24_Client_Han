function Open1000001052(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
     

	 
	if weizs.Count<4 then 
	    SendSysMsg(UserWorldId,"Cần 25 vị trí trong túi đồ", 9)
	    return 
	end
		
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1000000333,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,16900090,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,26900078,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) 
	UpUseItme(UserWorldId,site,1)
end
	
	
