function Open999000543(UserWorldId, ItmeId, site, number) 
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)

		if Player.Player_Job > 13 then
			SendSysMsg(UserWorldId,"Nhân vật không được hỗ trợ", 10, "Msg")
			return
		end
		
		if Player.Player_Zx == 0  then
			SendSysMsg(UserWorldId,"Nhan vat chua thang chuc", 10, "Msg")
			return
		end
		if weizs.Count< 25 then 
			SendSysMsg(UserWorldId,"Can 25 vi tri trong tui do", 9) --- kiểm tra vị trí còn trống
			return 
		end
	
	
						if Player.Player_Job==1 then 
						 --DAo chinh
							if Player.Player_Zx==1 then 	-- dao chinh					
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,100200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,100503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,100503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,100303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,100403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,100200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803038,weizs[1],1,20000010,110000120,110000120,20000010,20000010,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,100503038,weizs[2],1,20000010,110000120,110000120,20000010,20000010,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,100503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,100303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,100403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
								end
							--Dao ta
							elseif Player.Player_Zx== 2 then 
									if Player.Player_Sex== 1 then
									--nam
									AddItmeProp(UserWorldId,100200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,100803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
									AddItmeProp(UserWorldId,100503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,100503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,100303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,100403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
						
									
								
									else
									--nu
									AddItmeProp(UserWorldId,100200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,100803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
									AddItmeProp(UserWorldId,100503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,100503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,100303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,100403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
									end
								end
						-- kiem	
						elseif Player.Player_Job==2 then 
						-- Kiem Chinh
							if Player.Player_Zx==1 then 						
								if Player.Player_Sex==1 then
								--Nam
								AddItmeProp(UserWorldId,200200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,200503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,200503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,200303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,200503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)
								AddItmeProp(UserWorldId,200503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,200303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								end
							--kiem ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,200503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
						
								
							
								else
								--nu
							
								AddItmeProp(UserWorldId,200200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi-- lỗi
								AddItmeProp(UserWorldId,200803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,200503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,200503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0)--giap--
								
								
			
								
								end
							end
							--Thuong
						elseif Player.Player_Job==3 then 
							--Thuong Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then							
							--Nam
								AddItmeProp(UserWorldId,300200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,300803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,30503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,300503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,300303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,300403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,300200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,300803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,300503038,weizs[2],1,20000010,110000120,110000120,0,0,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,300503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,300303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,300403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
					
								
								end
							--thuong ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,300200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,300803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,300503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,300503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,300303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--aota--
								AddItmeProp(UserWorldId,300403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,300200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,300803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,300503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,300503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,300303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,300403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
				
								
								end
							end
						--Cung	
						elseif Player.Player_Job==4 then 
							--Cung Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,400200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,400503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,400503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,400303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,400503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,400503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,400303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
					
								
								end
							--cung ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,400503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
							
								
							
								else
								--nu
								AddItmeProp(UserWorldId,400200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,400503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								
								end
							end
						--Dai Phu	
						elseif Player.Player_Job==5 then 
							--Dai Phu Chinh
							if Player.Player_Zx==1 then 
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,500200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,500803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,500503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,500403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,500200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,500803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,500503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,500303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,500403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
                                
								
								end
							--dai phu ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
							   AddItmeProp(UserWorldId,500200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
						       AddItmeProp(UserWorldId,500803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
							   AddItmeProp(UserWorldId,500503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,500503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,500303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
							   AddItmeProp(UserWorldId,500403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								
							
								else
								--nu
								AddItmeProp(UserWorldId,500200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,500803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,500503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,500503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,500303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,500403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								
								end
							end
						--Ninja
						elseif Player.Player_Job==6 then 
							--Ninja Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,700200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,700803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,700503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,700503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,700303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,700403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
				
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,700200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,700803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,700503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,700503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,700303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,700403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
				
								
								end
							--ninja ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,700200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,700803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,700503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,700503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,700303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,700403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
			
								
							
								else
								--nu
								AddItmeProp(UserWorldId,700200328,weizs[0],1,10000013,80000002,80000002,80000002,80000002,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,700803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,700503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,700503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,700303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,700403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
					
								
								end
							end
						--Cam Su
						elseif Player.Player_Job==7 then 
							--Cam Su Chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,800200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,800503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,800503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,800303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,800403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,800200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,800503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,800503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tay--
								AddItmeProp(UserWorldId,800303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,800403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								end 
							--cam su ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,800200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,800503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,800503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,800303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,800403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap---
							
								
							
								else
								--nu
								AddItmeProp(UserWorldId,800200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,800803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,800503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,800503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,800303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,800403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								end
							end
							--han bao quan
						elseif Player.Player_Job==8 then 
							--han bao quan chinh
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
								AddItmeProp(UserWorldId,100200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,100503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--aota--
								AddItmeProp(UserWorldId,100403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								else
								--Nu
								AddItmeProp(UserWorldId,100200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,100503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,100403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								end
							--HBQ ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,100200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,100503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,100403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
							
								else
								--nu
								AddItmeProp(UserWorldId,100200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,100803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,100503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,100303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,100403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								end
							end
							--DAM HOA LIEN
						elseif Player.Player_Job==9 then 
							--dam hoa lien chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
							   AddItmeProp(UserWorldId,200200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
						       AddItmeProp(UserWorldId,200803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
							   AddItmeProp(UserWorldId,200503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,200503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,200303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
							   AddItmeProp(UserWorldId,200403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,200200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,200503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								
								end
							--DHL ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,200200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,200503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								
							
								else
								--nu
								AddItmeProp(UserWorldId,200200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,200803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,200503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,200303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,200403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
                                									
								end
							end
							--QS
						elseif Player.Player_Job==10 then 
							--QS 9
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
							   AddItmeProp(UserWorldId,900200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
							   AddItmeProp(UserWorldId,900803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
							   AddItmeProp(UserWorldId,900503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,900503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
							   AddItmeProp(UserWorldId,900303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
							   AddItmeProp(UserWorldId,900403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
					
								
								
								else
								--Nu
								AddItmeProp(UserWorldId,900200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,900803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,900503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,900403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
								
								end
							--QS ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,900200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,900803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,900503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,900403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
		
								
								
								else
								--nu
								AddItmeProp(UserWorldId,900200328,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,900803038,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,900503038,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900503038,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,900303038,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,900403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
					
								
								end
							end
							elseif Player.Player_Job==11 then 
							--dieu yen chinh phai
							if Player.Player_Zx==1 then 							
								if Player.Player_Sex==1 then
							--Nam
							    AddItmeProp(UserWorldId,400200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap-

						

								
								
								else
								--Nu
								AddItmeProp(UserWorldId,400200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chan--
								AddItmeProp(UserWorldId,400503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
								end
							--dieu yen ta
							elseif Player.Player_Zx==2 then 
								if Player.Player_Sex==1 then
								--nam
								AddItmeProp(UserWorldId,400200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,400503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
								
							    
								
								else
								--nu
								AddItmeProp(UserWorldId,400200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
								AddItmeProp(UserWorldId,400803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
								AddItmeProp(UserWorldId,400503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
								AddItmeProp(UserWorldId,400303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
								AddItmeProp(UserWorldId,400403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
						
														
								end
							end
							elseif Player.Player_Job==12 then 
								--Tu hao chinh phai
								if Player.Player_Zx==1 then 							
									if Player.Player_Sex==1 then
									--Nam
									AddItmeProp(UserWorldId,300204006,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,400803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
									AddItmeProp(UserWorldId,400503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,400503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,310304010,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,100403039,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
										
										else
										--Nu
										AddItmeProp(UserWorldId,300200340,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,300803069,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,300503069,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,300503069,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,300303069,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,300403070,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
							
												
									end
								--Tu hao ta phai
								elseif Player.Player_Zx==2 then 
									if Player.Player_Sex==1 then
										--nam
										AddItmeProp(UserWorldId,300200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,300803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
										AddItmeProp(UserWorldId,300503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
										AddItmeProp(UserWorldId,300503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
										AddItmeProp(UserWorldId,300303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,300403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
									
										else
										--nu
										AddItmeProp(UserWorldId,300200340,weizs[0],1,0,0,0,0,0,0,0,0,0,0)--vukhi--
										AddItmeProp(UserWorldId,300803069,weizs[1],1,0,0,0,0,0,0,0,0,0,0)--chan--
										AddItmeProp(UserWorldId,300503069,weizs[2],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,300503069,weizs[3],1,0,0,0,0,0,0,0,0,0,0)--tay--
										AddItmeProp(UserWorldId,300303069,weizs[4],1,0,0,0,0,0,0,0,0,0,0)--ao--
										AddItmeProp(UserWorldId,300403070,weizs[5],1,0,0,0,0,0,0,0,0,0,0) --giap--
												
									end
								end
							elseif Player.Player_Job==13 then 
								if Player.Player_Zx==1 then 	
									AddItmeProp(UserWorldId,500200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,500803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
									AddItmeProp(UserWorldId,500503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,500503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,500303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,500403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
			
								elseif Player.Player_Zx==2 then 
									AddItmeProp(UserWorldId,500200368,weizs[0],1,10000013,70000040,70000040,70000040,70000040,0,0,0,0,0)--vukhi--
									AddItmeProp(UserWorldId,500803078,weizs[1],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--chanta--
									AddItmeProp(UserWorldId,500503078,weizs[2],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,500503078,weizs[3],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--tayta--
									AddItmeProp(UserWorldId,500303078,weizs[4],1,20000010,110000120,110000120,110000120,110000120,0,0,0,0,0)--ao--
									AddItmeProp(UserWorldId,500403079,weizs[5],1,20000010,110000120,110000120,0,0,0,0,0,0,0) --giap--
							
								end
						    --- ket thuc
						end-- ket thuc check job
						
			
	
                    	UpUseItme(UserWorldId,site,1)
end
						