function Open999000550(UserWorldId, ItmeId, site, number)
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
	
	if Player.Player_Level < 35 then 
		SendSysMsg(UserWorldId,"Yêu câ?u level 35 & Gia Nhâ?p Thê? L??c", 10, "TIP")
		return 
		
	elseif Player.Player_Job_Leve < 2 then 
		SendSysMsg(UserWorldId,"Ba?n câ?n Gia Nhâ?p Thê? L??c", 10, "TIP")
		SendSysMsg(UserWorldId,"Ha?y ?ê?n Môn Chu? ?ê? Th?ng Ch??c", 10, "TIP")
		return 
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tu?i ?ô? Không ?u? Chô? Trô?ng", 9,"TIP")
		return 
	end
				
	
	                    if Player.Player_Job==1 then 
						 --DAo chinh
							if Player.Player_Zx==1 then 	-- dao chinh					
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,100201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--Dao ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
								-------------SET-Trang-Suc-150----------------------
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						-- kiem	
						elseif Player.Player_Job==2 then 
						-- Kiem Chinh
							if Player.Player_Zx==1 then 						
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,200201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--kiem ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--Thuong
						elseif Player.Player_Job==3 then 
							--Thuong Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then							
							--Nam
								AddItmeProp(UserWorldId,300201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,310301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,300201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,320301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--thuong ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,300202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,310302015,weizs[4],1,0,0,0,0,0,0,0,0,1,0)--aota--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,300202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,320302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Cung	
						elseif Player.Player_Job==4 then 
							--Cung Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400201251,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400201251,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--cung ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400202261,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,400202261,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Dai Phu	
						elseif Player.Player_Job==5 then 
							--Dai Phu Chinh
							if Player.Player_Zx==1 then 
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,500201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,510301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,500201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,520301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--dai phu ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,500202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,510302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,500202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,520302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Ninja
						elseif Player.Player_Job==6 then 
							--Ninja Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,700201251,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,710301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,700201251,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,720301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--ninja ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,700202261,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,710302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--

								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,700202261,weizs[0],1,10000010,80000002,80000002,80000002,80000002,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,720302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Cam Su
						elseif Player.Player_Job==7 then 
							--Cam Su Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,800201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,810301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,800201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,820301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--cam su ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,800202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,810302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,800202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,820302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--han bao quan
						elseif Player.Player_Job==8 then 
							--han bao quan chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,100204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110304015,weizs[4],1,0,0,0,0,0,0,0,0,1,0)--aota--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--HBQ ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--DAM HOA LIEN
						elseif Player.Player_Job==9 then 
							--dam hoa lien chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,200204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								end
							--DHL ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
                                									
								end
							end
							--QS
						elseif Player.Player_Job==10 then 
							--QS 9
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,900201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,910301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,900201251,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,920301015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--QS ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,900202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,910302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								

								else
								--nu
								AddItmeProp(UserWorldId,900202261,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,920302015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								end
							end
							elseif Player.Player_Job==11 then 
							--dieu yen chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,800117,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,500116,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,500116,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--

								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,800117,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,500116,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,500116,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								end
							--dieu yen ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802117,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502116,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502116,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								else
								--nu
								AddItmeProp(UserWorldId,400204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802117,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502116,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502116,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
														
								end
							end
							elseif Player.Player_Job==12 then 
								--Tu hao chinh phai
								if Player.Player_Zx==1 then 							
									if Player.Player_Sex==1 then
									--Nam
										AddItmeProp(UserWorldId,300204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
										else
										--Nu
										AddItmeProp(UserWorldId,300204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--		
									end
								--Tu hao ta phai
								elseif Player.Player_Zx==2 then 
									if Player.Player_Sex==1 then
										--nam
										AddItmeProp(UserWorldId,300204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
										else
										--nu
										AddItmeProp(UserWorldId,300204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--						
									end
								end
							elseif Player.Player_Job==13 then 
								if Player.Player_Zx==1 then 	
									AddItmeProp(UserWorldId,500204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
									AddItmeProp(UserWorldId,801017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
									AddItmeProp(UserWorldId,501016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,501016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,520304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								elseif Player.Player_Zx==2 then 
									AddItmeProp(UserWorldId,500204010,weizs[0],1,10000010,70000033,70000033,70000033,70000033,0,0,0,1,0)--vukhi--
									AddItmeProp(UserWorldId,802017,weizs[1],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--chan--
									AddItmeProp(UserWorldId,502016,weizs[2],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,502016,weizs[3],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,520304015,weizs[4],1,20000010,20000010,20000010,20000010,20000010,0,0,0,1,0)--ao--
								end
						    --- ket thuc
						end -- ket thuc check job
	UpUseItme(UserWorldId,site,1)
end