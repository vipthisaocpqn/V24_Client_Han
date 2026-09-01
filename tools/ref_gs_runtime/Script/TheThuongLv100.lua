function Open999000542(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

	if Player.Player_Job > 13 then
		SendSysMsg(UserWorldId,"Nhan vat khong duoc ho tro !!", 10, "Msg")
		return
	end
	
	if Player.Player_Level < 100 then
		SendSysMsg(UserWorldId,"Level duoi 100 khong the su dung!", 10, "Msg")
		return
	end
	
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tui do can 25 cho trong!", 9,"Msg")
		return 
	end
	
	
	
	if Player.Player_Sex == 1 then
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,111301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,211301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,311301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,411301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,511301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,711301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,811301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,111304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,211304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,911301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,411304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,311304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	else
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,121301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,221301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,320301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,421301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,521301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,721301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,821301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,121304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,221304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,921301010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,421304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,311304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304010,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	end
	
		local weiz909000003=GetPackage(UserWorldId) -- Vu Khi
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,101200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,201200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,301200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,401200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,501200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,701200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,801200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,801200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,100204016,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,200204016,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,901200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,901200015,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,400204016,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 12 then
		AddItmeProp(UserWorldId,300204016,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 13 then
		AddItmeProp(UserWorldId,500204016,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		end
	
	-- Giap Tay 
	if Player.Player_Job == 11 then
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500111,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500111,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1800112,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	else
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1501011,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1501011,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1801012,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	end	
			
UpUseItme(UserWorldId,site,1)
end
						