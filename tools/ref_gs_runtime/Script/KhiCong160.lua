function KhiCong160(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Level < 160 then
		SendSysMsg(UserWorldId,"CâÌn ðaòt level 160 mõìi coì thêÒ sýÒ duòng!", 9) 
		return
	end
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000001345,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001460,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001473,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000001346,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001461,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001474,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
		
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000001347,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001462,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001475,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000001348,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001463,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001476,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000001349,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001464,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001477,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000001350,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001465,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001478,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000001351,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001466,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001479,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000001352,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001467,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001480,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000001353,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001468,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001481,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001354,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001469,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
            AddItmeProp(UserWorldId,1000001482,weizs[6],1,0,0,0,0,0,0,0,0,0,0);			
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001355,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001470,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001483,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001356,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001471,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001484,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001357,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001472,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001485,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	UpUseItme(UserWorldId,site,1)
end