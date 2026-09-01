function Open1008000527(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,96)

	if Player.Player_Job > 13 then
		SendSysMsg(UserWorldId,"Nhân vật không được hỗ trợ", 10, "Msg")
		return
	end
	
	
	if weizs.Count<66 then 
		SendSysMsg(UserWorldId,"Cần 66 vị trí trong túi đồ", 9,"Msg")
		return 
	end
	
	
	
	if Player.Player_Sex == 1 then
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,111300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,211300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,310300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,411300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,511300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,711300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,811300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,111304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,211304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,911300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,411304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	else
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,121300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,221300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,320300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,421300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,521300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,721300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,821300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,121304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,221304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,921300003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,421304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304003,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	end
	
		local weiz909000003=GetPackage(UserWorldId) -- Vu Khi
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,101200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,201200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,301200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,401200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,501200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,701200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,801200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,801200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,100204013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,200204013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,901200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,901200012,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,400204013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 12 then
		AddItmeProp(UserWorldId,300204013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 13 then
		AddItmeProp(UserWorldId,500204013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		end
	
	-- Giap Tay 
	if Player.Player_Job == 11 then
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500104,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500104,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1800105,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	else
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500004,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500004,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1800005,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	end
	
	
	-- Ung
	 
	--
	if Player.Player_Job==4  then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000000148,weiz909000003,100,0,0,0,0,0,0,0,0,0,0) -- mũi tên
	end
	if Player.Player_Job==11  then
		local weiz909000003=GetPackage(UserWorldId) 
		AddItmeProp(UserWorldId,1000000148,weiz909000003,100,0,0,0,0,0,0,0,0,0,0) -- mũi tên
	end
	local weiz1=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1700101,weiz1,1,0,0,0,0,0,0,0,0,0,0) -- auto
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,999000548,weiz909000003,1,0,0,0,0,0,0,0,0,0,0) -- TheThuong100
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1007000003,weiz909000003,1,2000000010,0,0,0,0,0,0,0,0,7)
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1008000068,weiz909000003,1,0,2010600000,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1008000069,weiz909000003,1,0,2010600000,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1008000188,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,1008000266,weiz909000003,1,0,200000000,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId) 
    AddItmeProp(UserWorldId,1008001025,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,8000008,weiz909000003,1,0,0,0,0,0,0,0,0,0,0)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,999000627,weiz909000003,1,0,0,0,0,0,0,0,0,1,0)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId)
	AddItmeProp(UserWorldId,1008001836,weiz909000003,1,0,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1000001304,weiz909000003,1,0,0,0,0,0,0,0,0,1,7) 
	local weiz909000003=GetPackage(UserWorldId) 
	if Player.Player_Sex== 1 then --neu la nam
		AddItmeProp(UserWorldId,16900006,weiz909000003,1,0,80000001,80000001,80000001,80000001,0,0,0,1,10)
		else
		AddItmeProp(UserWorldId,26900005,weiz909000003,1,0,80000001,80000001,80000001,80000001,0,0,0,1,10)
	end
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1008000212,weiz909000003,1,2000000003,0,0,0,0,0,0,0,1,7)
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1008000213,weiz909000003,1,2000000003,0,0,0,0,0,0,0,1,7) 
	UpUseItme(UserWorldId,site,1)
end