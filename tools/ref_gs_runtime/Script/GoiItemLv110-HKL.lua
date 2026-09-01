function Open999000004(UserWorldId, ItmeId, site, number)
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
	
	if Player.Player_Level < 35 then 
		SendSysMsg(UserWorldId,"Yêu câÌu level 35 & Gia Nhâòp Thêì Lýòc", 10, "TIP")
		return 
		
	elseif Player.Player_Job_Leve < 2 then 
		SendSysMsg(UserWorldId,"Baòn câÌn Gia Nhâòp Thêì Lýòc", 10, "TIP")
		SendSysMsg(UserWorldId,"HaÞy ðêìn Môn ChuÒ ðêÒ Thãng Chýìc", 10, "TIP")
		return 
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tuìi ÐôÌ Không ÐuÒ ChôÞ Trôìng", 9,"TIP")
		return 
	end
				
	
	                    if Player.Player_Job==1 then 
						 --DAo chinh
							if Player.Player_Zx==1 then 	-- dao chinh					
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,100201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								AddItmeProp(UserWorldId,400020,weizs[5],1,20000015,110000150,110000150,0,0,0,1,0)--giap--
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--Dao ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
								-------------SET-Trang-Suc-150----------------------
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						-- kiem	
						elseif Player.Player_Job==2 then 
						-- Kiem Chinh
							if Player.Player_Zx==1 then 						
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,200201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--kiem ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--Thuong
						elseif Player.Player_Job==3 then 
							--Thuong Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then							
							--Nam
								AddItmeProp(UserWorldId,300201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,310301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,300201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,320301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--thuong ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,300202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,310302027,weizs[4],1,0,0,0,1,0,0,0,0,1,0)--aota--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,300202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,320302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Cung	
						elseif Player.Player_Job==4 then 
							--Cung Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400201266,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400201266,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--cung ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400202276,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,400202276,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Dai Phu	
						elseif Player.Player_Job==5 then 
							--Dai Phu Chinh
							if Player.Player_Zx==1 then 
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,500201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,510301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,500201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,520301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--dai phu ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,500202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,510302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,500202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,520302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Ninja
						elseif Player.Player_Job==6 then 
							--Ninja Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,700201266,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,710301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,700201266,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,720301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--ninja ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,700202276,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,710302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--

								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,700202276,weizs[0],1,10000015,80000004,80000004,80000004,80000004,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,720302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
						--Cam Su
						elseif Player.Player_Job==7 then 
							--Cam Su Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,800201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,810301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,800201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,820301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--cam su ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,800202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,810302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--

								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,800202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,820302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--han bao quan
						elseif Player.Player_Job==8 then 
							--han bao quan chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,100204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110304027,weizs[4],1,0,0,0,1,0,0,0,0,1,0)--aota--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--HBQ ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,110304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,120304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							end
							--DAM HOA LIEN
						elseif Player.Player_Job==9 then 
							--dam hoa lien chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,200204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								end
							--DHL ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,210304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,220304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
                                									
								end
							end
							--QS
						elseif Player.Player_Job==10 then 
							--QS 9
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,900201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,910301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,900201266,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,920301027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								
							
								
								
								
								
								
								end
							--QS ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,900202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,910302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								

								else
								--nu
								AddItmeProp(UserWorldId,900202276,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,920302027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								end
							end
							elseif Player.Player_Job==11 then 
							--dieu yen chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,800125,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,500124,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,500124,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--

								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,800125,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,500124,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,500124,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								end
							--dieu yen ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802125,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502124,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502124,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,410304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								else
								--nu
								AddItmeProp(UserWorldId,400204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
								AddItmeProp(UserWorldId,802125,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
								AddItmeProp(UserWorldId,502124,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,502124,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
								AddItmeProp(UserWorldId,420304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
														
								end
							end
							elseif Player.Player_Job==12 then 
								--Tu hao chinh phai
								if Player.Player_Zx==1 then 							
									if Player.Player_Sex==1 then
									--Nam
										AddItmeProp(UserWorldId,300204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
										else
										--Nu
										AddItmeProp(UserWorldId,300204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--		
									end
								--Tu hao ta phai
								elseif Player.Player_Zx==2 then 
									if Player.Player_Sex==1 then
										--nam
										AddItmeProp(UserWorldId,300204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
										else
										--nu
										AddItmeProp(UserWorldId,300204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
										AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
										AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
										AddItmeProp(UserWorldId,310304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--						
									end
								end
							elseif Player.Player_Job==13 then 
								if Player.Player_Zx==1 then 	
									AddItmeProp(UserWorldId,500204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
									AddItmeProp(UserWorldId,801025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
									AddItmeProp(UserWorldId,501024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,501024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,520304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								elseif Player.Player_Zx==2 then 
									AddItmeProp(UserWorldId,500204042,weizs[0],1,10000015,70000050,70000050,70000050,70000050,0,0,0,1,0)--vukhi--
									AddItmeProp(UserWorldId,802025,weizs[1],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--chan--
									AddItmeProp(UserWorldId,502024,weizs[2],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,502024,weizs[3],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--tay--
									AddItmeProp(UserWorldId,520304027,weizs[4],1,20000015,110000150,110000150,110000150,110000150,0,0,0,1,0)--ao--
								end
						    --- ket thuc
						end -- ket thuc check job
	UpUseItme(UserWorldId,site,1)
end