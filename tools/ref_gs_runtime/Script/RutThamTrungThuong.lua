function RutThamMayMan(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)	

	local weizs=GetPackages(UserWorldId,66)
	if weizs.Count < 1 then 
		SendSysMsg(UserWorldId,"Khong du 1 o trong tui do", 10, "System")
		return 
	end
	if Player.Player_Money < 500000 then
		SendSysMsg(UserWorldId,"Hanh trang khong du 500,000 Gold", 10, "System")
		return
    end
	local henxui=math.random(0,9999999)
	if henxui <= 10 then 
	AddItmeProp(UserWorldId,1000001187,weizs[0],1,0,0,0,0,0,0,0,0,0,0)
	else 
	SendSysMsg(UserWorldId,"Chuc ban may man lan sau", 10, "System")
	end
	Player.Player_Money=Player.Player_Money-500000
	UpUseItme(UserWorldId,site,1)
	UpMoney(UserWorldId)
end