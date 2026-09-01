function KhiCong150(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 150 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 150 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000001211,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001224,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000001212,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001225,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000001213,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001226,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000001214,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001227,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000001215,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001228,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000001216,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001229,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000001217,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001230,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000001218,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001231,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000001219,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001232,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001220,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001233,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001221,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001234,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001222,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001235,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001296,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001297,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
	end
	UpUseItme(UserWorldId,site,1)
end