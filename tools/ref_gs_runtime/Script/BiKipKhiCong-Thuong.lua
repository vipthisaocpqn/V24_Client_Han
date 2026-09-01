function BiKipKhiCongThuong(UserWorldId, ItmeId, site, number)
local weizs=GetPackages(UserWorldId,66)
local vatpham = math.random(1,5)
local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000000349,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000440,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000482,weizs[2],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001014,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001015,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001211,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001224,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 2 then
		AddItmeProp(UserWorldId,1000000350,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000441,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000483,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001016,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001017,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001212,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001225,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
		
	if Player.Player_Job == 3 then
		AddItmeProp(UserWorldId,1000000352,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000442,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000484,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001018,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001019,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001213,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001226,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000000353,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000443,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000485,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001020,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001021,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001214,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001227,weizs[6],1,0,0,0,0,0,0,0,0,0,0);			
	end
	
	if Player.Player_Job == 5 then
		AddItmeProp(UserWorldId,1000000354,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000444,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000486,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001022,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001023,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001215,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001228,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 6 then
		AddItmeProp(UserWorldId,1000000355,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000445,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000487,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001024,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001025,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001216,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001229,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
	if Player.Player_Job == 7 then
		AddItmeProp(UserWorldId,1000000477,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000478,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000479,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001026,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001027,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001217,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001230,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 8 then
		AddItmeProp(UserWorldId,1000000561,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000562,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000563,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001028,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001029,weizs[4],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001218,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001231,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 9 then
		AddItmeProp(UserWorldId,1000001002,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000441,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000483,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001030,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001031,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001219,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001232,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 10 then
		AddItmeProp(UserWorldId,1000001091,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001092,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001093,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001094,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001095,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001220,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001233,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,1000001524,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001525,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001526,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001527,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001528,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001221,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001234,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 12 then
		AddItmeProp(UserWorldId,1000001155,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001156,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001157,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001158,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001159,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001222,weizs[5],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001235,weizs[6],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 13 then
		AddItmeProp(UserWorldId,1000001291,weizs[0],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001292,weizs[1],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001293,weizs[2],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001294,weizs[3],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000001295,weizs[4],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001296,weizs[5],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000001297,weizs[6],1,0,0,0,0,0,0,0,0,0,0);
	end
	UpUseItme(UserWorldId,site,1)
end