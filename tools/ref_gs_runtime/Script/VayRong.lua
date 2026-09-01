function VayRong(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
local weizs=GetPackages(UserWorldId,66)
	

	local weiz1=GetPakItemNum(UserWorldId,999000901,20)
	if weiz1==-1 then 
		SendSysMsg(UserWorldId,"Baòn Không ÐuÒ 20 VaÒy RôÌng", 10, "TIP")
		return 
	end	
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1000001064,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	DelItme(UserWorldId,weiz1,20)
	UpMoney(UserWorldId)
end
