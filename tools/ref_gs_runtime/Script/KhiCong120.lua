function KhiCong120(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 120 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 120 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000000440,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000000441,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
		
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000000442,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000000443,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000000444,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000000445,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000000478,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000000563,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000000441,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001091,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001525,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001156,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001292,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	UpUseItme(UserWorldId,site,1)
end