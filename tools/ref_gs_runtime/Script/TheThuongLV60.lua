function Open999000548(UserWorldId, ItmeId, site, number)
local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

	if Player.Player_Job > 13 then
		SendSysMsg(UserWorldId,"Nhân vật không được hỗ trợ", 10, "Msg")
		return
	end
	
	if Player.Player_Level < 60 then
		SendSysMsg(UserWorldId,"Level duoi 60 khong the su dung!", 10, "Msg")
		return
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Cần 25 vị trí trong túi đồ", 9,"Msg")
		return 
	end
	
	if Player.Player_Sex == 1 then
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,111301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,211301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,311301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,411301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,511301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,711301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,811301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,111304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,211304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,911301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,411304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	else
		local weiz909000003=GetPackage(UserWorldId) 
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,121301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,221301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,320301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,421301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,521301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,721301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
		AddItmeProp(UserWorldId,821301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,121304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,221304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
		AddItmeProp(UserWorldId,921301006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==11 then
		AddItmeProp(UserWorldId,421304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==12 then
		AddItmeProp(UserWorldId,310304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==13 then
		AddItmeProp(UserWorldId,520304006,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
		end
	end
	
		local weiz909000003=GetPackage(UserWorldId) -- Vu Khi
		if Player.Player_Job==1 then
		AddItmeProp(UserWorldId,101200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==2 then
		AddItmeProp(UserWorldId,201200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==3 then
		AddItmeProp(UserWorldId,301200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==4 then
		AddItmeProp(UserWorldId,401200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==5 then
		AddItmeProp(UserWorldId,501200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  		
		elseif Player.Player_Job==6 then
		AddItmeProp(UserWorldId,701200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==7 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,801200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,801200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job==8 then
		AddItmeProp(UserWorldId,100204014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==9 then
		AddItmeProp(UserWorldId,200204014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job==10 then
			if Player.Player_Zx == 1 then
			AddItmeProp(UserWorldId,901200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			else
			AddItmeProp(UserWorldId,901200013,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
			end
		elseif Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,400204014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 12 then
		AddItmeProp(UserWorldId,300204014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		elseif Player.Player_Job == 13 then
		AddItmeProp(UserWorldId,500204014,weiz909000003,1,10000010,70000100,10000050,0,0,0,0,0,1,7)  
		end
	
	-- Giap Tay 
	if Player.Player_Job == 11 then
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500107,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1500107,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1800108,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	else
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1501007,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1501007,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7)  
	local weiz909000003=GetPackage(UserWorldId) 
	AddItmeProp(UserWorldId,1801008,weiz909000003,1,20000007,0,0,0,0,0,0,0,1,7) 
	end
	UpUseItme(UserWorldId,site,1)
end