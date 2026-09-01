function Open999000088(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
	if Player.Player_Money < 5000000 then
		SendSysMsg(UserWorldId,"Hanh trang khong du 5,000,000 Gold", 10, "System")
		return
    end

	local weiz1=GetPakItemNum(UserWorldId,999000088,5)
	if weiz1==-1 then 
		SendSysMsg(UserWorldId,"Ban khong du 5 Manh Dong", 10, "Event")
		return 
	end	
	Player.Player_Coin=Player.Player_Coin+1
	Player.Player_Money=Player.Player_Money-5000000
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1000001504,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	UpUseItme(UserWorldId,weiz1,5)
	UpMoney(UserWorldId)
end
