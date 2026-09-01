function RutNHTKC1(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)	
local kcdao = math.random(8010,8019)
local kckiem =math.random(8020,8029)
local kcthuong =math.random(8030,8039)
local kccung = math.random(8040,8049)
local kcdp = math.random(8050,8059)
local kcninja = math.random(8070,8079)
local kccamsu = math.random(8080,8089)
local HBQ = math.random(8250,8260)
local thuattoan = math.random(554,559)
local DHL = math.random(8270,8280)
local kcQS = math.random(8550,8560)
local kcDIEUYEN = math.random(8650,8661)
local kcTUHAO = math.random(8280,8291)
local kcThanThu = math.random(8450,8460)
local weizs=GetPackages(UserWorldId,20)
local Job1 = kcdao * 100+1; -- oke
local Job2 = kckiem * 100+1; -- oke
local Job3 = kcthuong * 100+1; -- oke
local Job4 = kccung * 100+1; -- oke
local Job5 = kcdp * 100+1; -- oke
local Job6 = kcninja * 100+1; -- oke
local Job7 = kccamsu * 100+1; -- oke
local Job8 = HBQ * 100+1; -- oke
local Job9 = DHL * 100+1; -- oke
local Job10 = kcQS * 100+1; --oke
local Job11 = kcDIEUYEN * 100+1; --oke
local Job12 = kcTUHAO * 100+1; -- oke
local Job13 = kcThanThu * 100+1; -- oke


local msg = string.format("%s value", Job8);

	-- if Player.Player_Level < 10 then
		-- SendSysMsg(UserWorldId,"Need Level 10", 9, "System")
		-- return
	-- end
	
	UpUseItme(UserWorldId,site,1)
	
	if Player.Player_Job == 1 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job1,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 2 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job2,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 3 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job3,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 4 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job4,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 5 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job5,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 6 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job6,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 7 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job7,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 8 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job8,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 9 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job9,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 10 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job10,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 11 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job11,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 12 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job12,0,0,0,0,0,0,0,0,0)
	elseif Player.Player_Job == 13 then
	AddItmeProp(UserWorldId,800000013,weizs[0],1,Job13,0,0,0,0,0,0,0,0,0)
	end
	
end