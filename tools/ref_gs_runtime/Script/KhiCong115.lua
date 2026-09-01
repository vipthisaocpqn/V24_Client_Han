function KhiCong115(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 115 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 115 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000000349,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 2 then
		AddItmeProp(UserWorldId,1000000350,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000000352,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000000353,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000000354,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000000355,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000000477,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000000561,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000001002,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001092,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001524,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001155,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001291,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
	end
	UpUseItme(UserWorldId,site,1)
end