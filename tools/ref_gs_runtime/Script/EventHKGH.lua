function EventHKVN(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
	if Player.Player_Money < 20000000 then
		SendSysMsg(UserWorldId,"Hanh trang khong du 20,000,000 Gold", 10, "System")
		return
    end
	
	local weiz1=GetPakItme(UserWorldId,900000156)
	if weiz1==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co chu [Hiep]", 10, "Event")
		return 
	end	
	
	local weiz2=GetPakItme(UserWorldId,900000157)
	if weiz2==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co chu [Khach]", 10, "Event")
		return 
	end
	
	local weiz3=GetPakItme(UserWorldId,900000158)
	if weiz3==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co chu [Giang]", 10, "Event")
		return 
	end
	
	local weiz4=GetPakItme(UserWorldId,900000159)
	if weiz4==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co chu [Ho]", 10, "Event")
		return 
	end
	
	Player.Player_Money=Player.Player_Money-20000000
	local weizs=GetPackages(UserWorldId,10)
	if weizs.Count < 1 then 
		SendSysMsg(UserWorldId,"Khong du 1 o trong tui do", 10, "System")
		return 
	end
	UpUseItme(UserWorldId,weiz1,1)
	UpUseItme(UserWorldId,weiz2,1)
	UpUseItme(UserWorldId,weiz3,1)
	UpUseItme(UserWorldId,weiz4,1)
	UpMoney(UserWorldId)
	AddItmeProp(UserWorldId,1000000286,weizs[0],1,0,0,0,0,0,0,0,0,0,0)
-- local henxui=GetRandom(0,500)
-- if henxui <= 10 then 
		-- local ranwx=GetRandom(1000,10000)
		-- local ranwxx = string.format("Bạn nhận được +%s điểm võ huân",ranwx)
		-- AddWuxunToCharacter(UserWorldId,ranwx)
		-- SendSysMsg(UserWorldId,ranwxx, 10)
	-- end	
end
