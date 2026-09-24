namespace RxjhServer;

/// <summary>
/// Client-derived target-count policy for native Job14 area skills.
///
/// V25 mugong.cfg declares the standard 3/3/4 area family and 7000407 with
/// the distinct 4/4/5 target contract. The database keeps only one base
/// target count; this policy preserves each level-aware expansion.
/// This class contains no V24 routing decision; callers must gate it to a
/// V25 Job14 session.
/// </summary>
public static class V25Job14AreaSkillPolicy
{
	public static bool IsAreaSkill(int skillPid)
	{
		return skillPid == 7000102 || skillPid == 7000104 || skillPid == 7000401 || skillPid == 7000402 || skillPid == 7000404 || skillPid == 7000405 || skillPid == 7000406 || skillPid == 7000407 || skillPid == 7000502 || V25Job14AscensionSkillPolicy.IsAreaSkill(skillPid);
	}

	public static int ResolveTargetCount(int skillPid, int learnedLevel, int databaseFallback)
	{
		if (!IsAreaSkill(skillPid))
		{
			return databaseFallback;
		}

		if (skillPid == 7000407 || skillPid == 7000502)
		{
			return learnedLevel >= 3 ? 5 : 4;
		}
		if (V25Job14AscensionSkillPolicy.IsAscensionSkill(skillPid))
		{
			return V25Job14AscensionSkillPolicy.ResolveTargetCount(skillPid, databaseFallback);
		}
		return learnedLevel >= 3 ? 4 : 3;
	}
}
