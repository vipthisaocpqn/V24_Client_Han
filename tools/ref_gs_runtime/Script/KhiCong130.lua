function KhiCong130(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 130 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 130 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000000482,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000000483,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000000484,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000000485,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000000486,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000000487,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000000479,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000000562,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000000483,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001093,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001526,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001157,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001293,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
	end
	UpUseItme(UserWorldId,site,1)
end