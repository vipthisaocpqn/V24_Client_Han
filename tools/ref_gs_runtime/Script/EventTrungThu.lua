function EventTrungThu(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,96)
	if Player.Player_Money < 5000000 then
		SendSysMsg(UserWorldId,"Hanh trang khong du 5,000,000 Gold", 10, "System")
		return
    end
	local weiz1=GetPakItme(UserWorldId,999000053)
	if weiz1==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co [Bot Lam Banh]", 10, "Event")
		return 
	end	
	
	local weiz2=GetPakItme(UserWorldId,999000054)
	if weiz2==-1 then 
		SendSysMsg(UserWorldId,"Ban khong co chu [Gia Vi Lam Banh]", 10, "Event")
		return 
	end
	Player.Player_Money=Player.Player_Money-5000000
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,999000631,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	UpMoney(UserWorldId)
	UpUseItme(UserWorldId,weiz1,1)
	UpUseItme(UserWorldId,weiz2,1)
end