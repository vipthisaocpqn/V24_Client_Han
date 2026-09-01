function Open999000549(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

	if Player.Player_Job > 13 then
		SendSysMsg(UserWorldId,"Nhân vật không được hỗ trợ", 10, "Msg")
		return
	end
	
	if Player.Player_Level < 80 then
		SendSysMsg(UserWorldId,"Level duoi 80 khong the su dung!", 10, "Msg")
		return
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Cần 25 vị trí trong túi đồ", 9,"Msg")
		return 
	end
	
	if Player.Player_Sex == 1 then
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,111302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,211302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,310302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,411302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,511302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,711302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,811302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,111304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,211304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,911302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,411304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	else
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,121302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,221302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,320302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,421302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,521302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,721302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,821302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,121304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,221304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,921302008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,421304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	end
	
		local weiz909000003=GetPackage(UserWorldId) -- Vu Khi
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,101200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,201200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,301200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,401200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,501200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,701200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,801200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,801200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,100204015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,200204015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,901200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,901200014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,400204015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 12 then
		AddItmeProp(UserWorldId,300204015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 13 then
		AddItmeProp(UserWorldId,500204015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		end
	
	-- Giap Tay 
	if Player.Player_Job == 11 then
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500109,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500109,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1800110,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	else
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1502009,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1502009,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1802010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	end
	UpUseItme(UserWorldId,site,1)
end