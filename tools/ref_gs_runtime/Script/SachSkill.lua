function HocSkill(UserWorldId, ItmeId, site, number)
	local Player = GetPlayer(UserWorldId)
	local Itme = GetWorldItme(ItmeId)
	local weizs=GetPackages(UserWorldId,66)
	
	if weizs.Count<25 then 
		SendSysMsg(UserWorldId,"Tui do khong du cho trong", 9,"Msg")
		return 
	end
	local weiz=GetPackage(UserWorldId)
	AddSkillBook6(UserWorldId,weiz);
	AddSkillBook8(UserWorldId,weiz);		
	AddSkillBook9(UserWorldId,weiz);
	AddSkillBook10(UserWorldId,weiz);
	UpUseItme(UserWorldId,site,1)
end