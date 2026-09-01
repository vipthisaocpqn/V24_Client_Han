function BANGTHUA(UserWorldId, ItmeId, site, number) --999000002
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

		if Player.Player_Job > 13 then
			SendSysMsg(UserWorldId,"Nh�n v��t kh�ng ����c h�� tr��", 10, "Msg")
			return
		end
		
		
		if weizs.Count<3 then 
			SendSysMsg(UserWorldId,"C��n 3 vi� tri� trong tu�i ���", 9) --- ki?m tra v? tr� c?n tr?ng
			return 
		end
		SetPlayer_Wx(UserWorldId,15000)
		SendSysMsg(UserWorldId,"Nhâòn ðýõòc 15,000 VoÞ Huân!", 9)
		Player.Player_Coin=Player.Player_Coin+50
		local weiz909000003=GetPackage(UserWorldId) 
		AddItme(UserWorldId,1000001504,weiz909000003,50)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000389,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1008000389,weiz909000003,1,0,0,0,0,0,0,0,0,1,0) 
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000212,weiz909000003,1,2000000006,0,0,0,0,0,0,0,1,7)
		-- local weiz909000003=GetPackage(UserWorldId) 
		-- AddItmeProp(UserWorldId,1008000213,weiz909000003,1,2000000006,0,0,0,0,0,0,0,1,7) 
		UpUseItme(UserWorldId,site,1)
end