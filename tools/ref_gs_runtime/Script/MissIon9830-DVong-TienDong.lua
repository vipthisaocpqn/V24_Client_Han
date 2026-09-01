--Tools tao Script Lua nhiem vu Hiep Khach
--Ten nhiem vu: ([GM] Qua? M??ng 2/9) --- So buoc: (2)
function MissIon9830(UserWorldId,QuestId, StepQuest, StatusQuest)
  local Player = GetPlayer(UserWorldId)
  local nhiemvu=GetLimitDays(UserWorldId, 9830, 5)
  local money = 50000000;
  local Msg2 = string.format("CâÌn %s ngân lıõng ğêÒ thıòc hiêòn nhiêòm vuò", money)
  local weizs=GetPackages(UserWorldId,66)
  
  
  local rate = math.random(1,100);
  local coin1 = math.random(1,5);
  local MsgCoin1 = string.format("Nhâòn ğıõòc %s TiêÌn ĞôÌng",coin1)
  local coin2 = math.random(1,10);
  local MsgCoin2 = string.format("Nhâòn ğıõòc %s TiêÌn ĞôÌng",coin2)
  local coin3	 = math.random(1,20);
  local MsgCoin3 = string.format("Nhâòn ğıõòc %s TiêÌn ĞôÌng",coin3)
  
--Cac buoc xu li nhiem vu
  if StepQuest==1 then
      if nhiemvu  then 
          SendSysMsg(UserWorldId,"Baòn ğaŞ hoaÌn thaÌnh NV trong ngaÌy !", 22, "Hêò Thôìng")
          SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)  --Chua du cap du yeu cau
	  elseif Player.Player_Money < money  then 
		  SendSysMsg(UserWorldId,Msg2, 22, "Hêò Thôìng")
          SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)  --Chua du cap du yeu cau
	  elseif Player.Player_Level < 35 then
		  SendSysMsg(UserWorldId,"Nhân vâòt level < 35 không thıòc hiêòn Quest !", 22, "Hêò Thôìng")
          SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)  --Chua du cap du yeu cau
      else
          local QuestLevel=GetQuestLevel(UserWorldId,QuestId)  --lay gia tri QuestLevel la buoc hien tai cua nhan vatt
          if QuestLevel==1 then  --neu dang o buoc 1
              local  bool900000600 = GetQuestItme(UserWorldId, 900000600, 5)  --kiem tra vat pham nhiem vu
              if bool900000600 then --du yeu cau
              AddQuestItme(UserWorldId,900000600,-5) --xoa vat pham nhiem vu
		      AddLimitDays(UserWorldId, 9830, 1)
			  Player.Player_Money=Player.Player_Money-money
			  UpMoney(UserWorldId)
			 
					if rate <= 20 then
					Player.Player_Coin=Player.Player_Coin+coin3
					local Slot=GetPackage(UserWorldId)
					AddItmeProp(UserWorldId,1000001504,Slot,coin3,0,0,0,0,0,0,0,0,0,0)
					SendSysMsg(UserWorldId,MsgCoin3, 22, "Hêò Thôìng")
					elseif rate > 20 and rate <= 50 then
						Player.Player_Coin=Player.Player_Coin+coin2
						local Slot=GetPackage(UserWorldId)
						AddItmeProp(UserWorldId,1000001504,Slot,coin2,0,0,0,0,0,0,0,0,0,0)
						SendSysMsg(UserWorldId,MsgCoin2, 22, "Hêò Thôìng")
					else
						Player.Player_Coin=Player.Player_Coin+coin1
						local Slot=GetPackage(UserWorldId)
						AddItmeProp(UserWorldId,1000001504,Slot,coin1,0,0,0,0,0,0,0,0,0,0)
						SendSysMsg(UserWorldId,MsgCoin1, 22, "Hêò Thôìng")
					end
			
			  
			  
-- VAT PHAM ROT RA KHI DANH QUAI --
-- ID VAT PHAM: ( 900000600 ) -- SO LUONG: ( 20 ) -- BUOC: ( 2 ) --
-- BAN DO: ( 101 ) -- X: ( 0 ) -- Y: ( 0 ) --
 
              StatusQuest=1
              AddQuest(UserWorldId,QuestId, StatusQuest) 
              SendMissionMsg(UserWorldId,QuestId, 11, StatusQuest)  --cho lam buoc tiep theo la 2
              else 
              SendSysMsg(UserWorldId,"Chua dat yeu cau, quay lai sau !", 9, "Hêò Thôìng")
              SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)  --cho lam buoc tiep theo la 2
              end 
          elseif QuestLevel==2 then
              local controng=GetPackages(UserWorldId,1)  --vi tri con trong
              if controng.Count < 1 then  --neu thung do day 
                SendSysMsg(UserWorldId,"Tui do khong du 1 khong gian trong!", 9, "Chuì yì")
                SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)
                return 
              else  --neu con cho trong
              local  bool900000600 = GetQuestItme(UserWorldId, 900000600, 5)  --kiem tra vat pham nhiem vu
              if bool900000600 then --du yeu cau
                  AddQuestItme(UserWorldId,900000600,-5) --xoa vat pham nhiem vu
				  AddLimitDays(UserWorldId, 9830, 1)
				  Player.Player_Money=Player.Player_Money-money
				  UpMoney(UserWorldId)
				
					if rate <= 20 then
					Player.Player_Coin=Player.Player_Coin+coin3
					AddItme(UserWorldId,Slot,1000001504,coin3)
					SendSysMsg(UserWorldId,MsgCoin3, 22, "Hêò Thôìng")
					elseif rate > 20 and rate <= 50 then
						Player.Player_Coin=Player.Player_Coin+coin2
						AddItme(UserWorldId,Slot,1000001504,coin2)
						SendSysMsg(UserWorldId,MsgCoin2, 22, "Hêò Thôìng")
					else
						Player.Player_Coin=Player.Player_Coin+coin1
						AddItme(UserWorldId,Slot,1000001504,coin1)
						SendSysMsg(UserWorldId,MsgCoin1, 22, "Hêò Thôìng")
					end
					
              StatusQuest=1  --dat buoc tiep theo la: 3
              AddQuest(UserWorldId, QuestId, StatusQuest)  --cho lam buoc tiep theo la: 3
              SendMissionMsg(UserWorldId,QuestId, 11, StatusQuest)  --cho lam buoc tiep theo la: 3
              else 
                  SendSysMsg(UserWorldId,"Chıa ğaòt yêu câÌu quay laòi sau !", 9, "Hêò Thôìng")
                  SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest) 
              end
              end
           else
           SendMissionMsg(UserWorldId,QuestId, 11, StatusQuest) 
           end
      end
  elseif StepQuest==2 then
      local QuestLevel=GetQuestLevel(UserWorldId,QuestId)
      if nhiemvu then  
          SendSysMsg(UserWorldId,"Baòn ğaŞ hoaÌn thaÌnh NV trong ngaÌy !", 22, "Hêò Thôìng")
          SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)  --chua dat yeu cau, quay lai sau
      else
         -- if QuestLevel==3 then 
            -- SendMissionMsg(UserWorldId,QuestId, 22, StatusQuest) 
         -- else
 
-- VAT PHAM ROT RA KHI DANH QUAI --
-- ID VAT PHAM: ( 900000600 ) -- SO LUONG: ( 20 ) -- BUOC: ( 1 ) --
-- BAN DO: ( 101 ) -- X: ( 0 ) -- Y: ( 0 ) --
 
            StatusQuest=1
            AddQuest(UserWorldId,QuestId, StatusQuest)
            SendMissionMsg(UserWorldId,QuestId, 21, StatusQuest)
            SendSysMsg(UserWorldId,"Nhan nhiem vu thanh cong !", 9, "Hêò Thôìng")
         --end
      end
  elseif StepQuest==3 then
      SendMissionMsg(UserWorldId,QuestId, 31, StatusQuest)
      SendSysMsg(UserWorldId,"Ban vua tu choi nhiem vu !", 9, "Hêò Thôìng")
  elseif StepQuest==4 then
      SendSysMsg(UserWorldId,"Huy bo nhiem vu thanh cong !", 9, "Hêò Thôìng")
  elseif StepQuest==5 then
      local QuestLevel=GetQuestLevel(UserWorldId,QuestId)
      -- if QuestLevel==3 then
      -- local controng=GetPackages(UserWorldId,1)  --vi tri con trong
        -- if controng.Count < 1 then  --neu thung do day 
          -- SendSysMsg(UserWorldId,"Tui do khong du 1 khong gian trong!", 9, "Chuì yì")
          -- SendMissionMsg(UserWorldId,QuestId, 12, StatusQuest)
          -- return 
        -- else  --neu con cho trong
			  -- weizs=GetPackages(UserWorldId,66)
              -- AddItmePropts(UserWorldId,1000000290,weiz909000003,10,0,0,0,0,0,0,0,0,0,0) 
        -- end 
              -- SendSysMsg(UserWorldId,"ChuÌc mÆ°Ì€ng baÌ£n Ä‘aÌƒ hoaÌ€n thaÌ€nh NV!!!",10,"Chuì yì") 
      -- end
      SendMissionMsg(UserWorldId,QuestId, 51, StatusQuest)
  end
end
