function PhieuAoChoangTuChon(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
local Itme = GetWorldItme(ItmeId)
SetPlayerRxpiont(UserWorldId,10,1)
SetActivate(UserWorldId,10,1)
SendSysMsg(UserWorldId,"Nhâòn ðýõòc 10Cash, ðêìn Cashshop ðêÒ lýòa aìo choaÌng!", 10)
UpUseItme(UserWorldId,site,1)
end