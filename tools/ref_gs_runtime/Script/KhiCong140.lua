function KhiCong140(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 140 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 140 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000001014,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001015,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000001016,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001017,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000001018,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001019,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000001020,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001021,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000001022,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001023,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000001024,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001025,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000001026,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001027,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000001028,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001029,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000001030,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001031,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001094,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001095,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001527,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001528,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001158,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001159,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001294,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001295,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	UpUseItme(UserWorldId,site,1)
end