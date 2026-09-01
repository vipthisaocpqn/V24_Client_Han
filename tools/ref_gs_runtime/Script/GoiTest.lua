function Open1008000527(UserWorldId, ItmeId, site, number)
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
	
	if Player.Player_Level < 35 then 
		SendSysMsg(UserWorldId,"Yeu cau 35 tro len va gia nhap the luc", 10, "Msg")
		return 
		
	elseif Player.Player_Job_Leve < 2 then 
		SendSysMsg(UserWorldId,"Ban can gia nhap The Luc", 10, "Msg")
		SendSysMsg(UserWorldId,"Den NPC mon chu de thang chuc", 10, "Msg")
		return 
	end
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tui do khong du cho trong", 9,"Msg")
		return 
	end
				
	
	                    if Player.Player_Job==1 then 
						 --DAo chinh
							if Player.Player_Zx==1 then 	-- dao chinh					
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,100201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,110301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,120301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--Dao ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,110302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								-------------SET-Trang-Suc-150----------------------
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,120302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
						-- kiem	
						elseif Player.Player_Job==2 then 
						-- Kiem Chinh
							if Player.Player_Zx==1 then 						
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,200201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,210301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,220301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--kiem ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,210302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,220302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
							--Thuong
						elseif Player.Player_Job==3 then 
							--Thuong Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then							
							--Nam
								AddItmeProp(UserWorldId,300201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,310301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,300201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,320301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--thuong ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,300202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,310302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--aota--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,300202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,320302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
						--Cung	
						elseif Player.Player_Job==4 then 
							--Cung Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,410301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,420301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--cung ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,410302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,400202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,420302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
						--Dai Phu	
						elseif Player.Player_Job==5 then 
							--Dai Phu Chinh
							if Player.Player_Zx==1 then 
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,500201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,510301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,500201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,520301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--dai phu ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,500202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,510302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,500202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,520302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
						--Ninja
						elseif Player.Player_Job==6 then 
							--Ninja Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,700201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,710301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,700201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,720301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--ninja ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,700202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,710302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,700202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,720302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
						--Cam Su
						elseif Player.Player_Job==7 then 
							--Cam Su Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,800201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,810301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,800201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,820301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--cam su ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,800202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,810302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,800202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,820302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
							--han bao quan
						elseif Player.Player_Job==8 then 
							--han bao quan chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,100204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,110304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--aota--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,120304020,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--HBQ ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,110304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,120304020,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
							--DAM HOA LIEN
						elseif Player.Player_Job==9 then 
							--dam hoa lien chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,200204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,210304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,220304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								end
							--DHL ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,210304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,220304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
                                									
								end
							end
							--QS
						elseif Player.Player_Job==10 then 
							--QS 9
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,900201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,910301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,900201262,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,920301023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							--QS ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,900202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,910302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap---
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								
								else
								--nu
								AddItmeProp(UserWorldId,900202272,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,920302023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
								AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
								AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
								AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
								AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								
								end
							end
							elseif Player.Player_Job==11 then 
							--dieu yen chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800120,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,500120,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500120,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,410304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400117,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800120,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,500120,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500120,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,420304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400117,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								
								end
							--dieu yen ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802120,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,502120,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,502120,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,410304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400117,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
							    
								
								else
								--nu
								AddItmeProp(UserWorldId,400204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,802120,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,502120,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,502120,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,420304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400117,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
								AddItmeProp(UserWorldId,123,weizs[6],1,0,80000004,70000014,30000200,0,0,0,0,0,0) --bongtay---
								AddItmeProp(UserWorldId,123,weizs[7],1,0,80000004,70000014,30000200,0,0,0,0,0,0) --bongtay---
								AddItmeProp(UserWorldId,100125,weizs[8],1,0,20000045,60000045,0,0,0,0,0,0,0) --daychuyen---
								AddItmeProp(UserWorldId,700128,weizs[9],1,0,10000045,70000019,0,0,0,0,0,0,0) --nhan--
								AddItmeProp(UserWorldId,700129,weizs[10],1,0,10000045,70000019,0,0,0,0,0,0,0) --nhan--
														
								end
							end
							elseif Player.Player_Job==12 then 
								--Tu hao chinh phai
								if Player.Player_Zx==1 then 							
									if Player.Player_Sex==1 then
									--Nam
										AddItmeProp(UserWorldId,300204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,310304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
										AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
										AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
										AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
										AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
										AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
												
										
										else
										--Nu
										AddItmeProp(UserWorldId,300204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,310304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
										AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
										AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
										AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
										AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
										AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
												
									end
								--Tu hao ta phai
								elseif Player.Player_Zx==2 then 
									if Player.Player_Sex==1 then
										--nam
										AddItmeProp(UserWorldId,300204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,310304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
										AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
										AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
										AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
										AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
										AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
										else
										--nu
										AddItmeProp(UserWorldId,300204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,310304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
										AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
										AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
										AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
										AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
										AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%						
									end
								end
							elseif Player.Player_Job==13 then 
								if Player.Player_Zx==1 then 	
									AddItmeProp(UserWorldId,500204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,801021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
									AddItmeProp(UserWorldId,501020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
									AddItmeProp(UserWorldId,501020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
									AddItmeProp(UserWorldId,520304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
									AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
									AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
									AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
									AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
									AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								elseif Player.Player_Zx==2 then 
									AddItmeProp(UserWorldId,500204032,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,802021,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
									AddItmeProp(UserWorldId,502020,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
									AddItmeProp(UserWorldId,502020,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
									AddItmeProp(UserWorldId,520304023,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,400017,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
									AddItmeProp(UserWorldId,23,weizs[6],1,0,80000005,70000030,30000800,0,0,0,0,0,0) --bongtay---kc5,clvc30,hp800
									AddItmeProp(UserWorldId,24,weizs[7],1,0,80000005,10000120,30000800,0,0,0,0,0,0) --bongtay---kc5,tc120,hp800
									AddItmeProp(UserWorldId,100028,weizs[8],1,0,20000090,60000090,30000100,0,0,0,0,0,0) --daychuyen---spn90,tlnt90,hp100
									AddItmeProp(UserWorldId,700028,weizs[9],1,0,10000090,10000050,0,0,0,0,0,0,0) --nhan--tc90,tc50
									AddItmeProp(UserWorldId,700029,weizs[10],1,0,10000090,70000038,0,0,0,0,0,0,0) --nhan--tc90,clvc38%
								end
						    --- ket thuc
						end -- ket thuc check job
					--end -- ket thuc random
					
				-- UpMoney(UserWorldId)
				-- SetPlayerLevel(UserWorldId,150)
	if Player.Player_Job == 1 then
			AddItmeProp(UserWorldId,1000000349,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000440,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000482,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001014,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001015,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 2 then
			AddItmeProp(UserWorldId,1000000350,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000441,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000483,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001016,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001017,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
		
	if Player.Player_Job == 3 then
			AddItmeProp(UserWorldId,1000000352,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000442,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000484,weizs[16],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001018,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001019,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 4 then
			AddItmeProp(UserWorldId,1000000353,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000443,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000485,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001020,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001021,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 5 then
			AddItmeProp(UserWorldId,1000000354,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000444,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000486,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001022,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001023,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 6 then
			AddItmeProp(UserWorldId,1000000355,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000445,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000487,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001024,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001025,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
		
	if Player.Player_Job == 7 then
			AddItmeProp(UserWorldId,1000000477,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000478,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000479,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001026,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001027,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 8 then
			AddItmeProp(UserWorldId,1000000561,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000562,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000563,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001028,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001029,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 9 then
			AddItmeProp(UserWorldId,1000001002,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000441,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000000483,weizs[16],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001030,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001031,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 10 then
			AddItmeProp(UserWorldId,1000001091,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001092,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001093,weizs[16],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001094,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001096,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 11 then
			AddItmeProp(UserWorldId,1000001524,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001525,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001526,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001527,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001528,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
	if Player.Player_Job == 12 then
			AddItmeProp(UserWorldId,1000001155,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001156,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001157,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001158,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001159,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	if Player.Player_Job == 13 then
			AddItmeProp(UserWorldId,1000001291,weizs[14],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001292,weizs[15],1,0,0,0,0,0,0,0,0,0,0);
			AddItmeProp(UserWorldId,1000001293,weizs[16],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001294,weizs[17],1,0,0,0,0,0,0,0,0,0,0);	
			AddItmeProp(UserWorldId,1000001295,weizs[18],1,0,0,0,0,0,0,0,0,0,0);	
	end
	
		AddItmeProp(UserWorldId,1000000357,weizs[19],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000358,weizs[20],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000359,weizs[21],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000000360,weizs[22],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000000361,weizs[23],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000362,weizs[24],1,0,0,0,0,0,0,0,0,0,0);
		AddItmeProp(UserWorldId,1000000363,weizs[25],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,1000000364,weizs[26],1,0,0,0,0,0,0,0,0,0,0);	
		AddItmeProp(UserWorldId,999000627,weizs[28],1,0,0,0,0,0,0,0,0,0,0)
		if Player.Player_Job == 4 or Player.Player_Job == 11 then
		AddItmeProp(UserWorldId,1000000148,weizs[13],10,0,0,0,0,0,0,0,0,0,0)
		end
		SetPlayerRxpiont(UserWorldId,50000,1)
		SendSysMsg(UserWorldId,"Nhan duoc 50000 Point", 10, "Msg")



	UpUseItme(UserWorldId,site,1)
end