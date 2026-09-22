namespace RxjhServer;

/// <summary>
/// Client-derived target-count policy for native Job14 area skills.
///
/// V25 mugong.cfg declares 7000102, 7000104, 7000401, 7000402, 7000404, 7000405 and 7000406 with the
/// final field 3 at levels 1/2 and 4 at level 3. The database can only keep
/// one base target count, so it stores 3 while this policy preserves the
/// level-3 expansion.
/// This class contains no V24 routing decision; callers must gate it to a
/// V25 Job14 session.
/// </summary>
public static class V25Job14AreaSkillPolicy
{
	public static bool IsAreaSkill(int skillPid)
	{
		return skillPid == 7000102 || skillPid == 7000104 || skillPid == 7000401 || skillPid == 7000402 || skillPid == 7000404 || skillPid == 7000405 || skillPid == 7000406;
	}

	public static int ResolveTargetCount(int skillPid, int learnedLevel, int databaseFallback)
	{
		if (!IsAreaSkill(skillPid))
		{
			return databaseFallback;
		}

		return learnedLevel >= 3 ? 4 : 3;
	}
}
