namespace RxjhServer;

/// <summary>
/// Client-derived contract for the two native V25 Job14 ascension martial
/// skills.  The legacy database stores only one linear delta, while
/// mugong.cfg defines seven exact ranks.  Keep this policy isolated so no
/// V24 or non-Job14 progression is changed.
/// </summary>
public static class V25Job14AscensionSkillPolicy
{
	private static readonly int[] RequiredJobLevels = { 6, 7, 8, 9, 10, 11, 12 };
	private static readonly int[] RequiredPlayerLevels = { 115, 125, 135, 145, 155, 165, 175 };
	private static readonly int[] RequiredExperience = { 200000, 400000, 600000, 800000, 1000000, 1200000, 1400000 };
	private static readonly int[] MpCosts = { 300, 330, 360, 390, 420, 450, 480 };

	/// <summary>
	/// Exact V25 class-23 promotion unlocks.  Player_Job == 14 is the GS-local
	/// compatibility label for that client class; do not remap these PIDs through
	/// legacy Job4 (job,type,index) lookup.
	///
	/// 7000601/7000602 are deliberately excluded: they are a separate ascension
	/// family and current evidence does not prove that they auto-unlock on 5->6.
	/// </summary>
	public static bool TryGetPromotionSkillGroup(int targetJobLevel, out int[] skillPids)
	{
		switch (targetJobLevel)
		{
		case 6:
			skillPids = new[] { 7004101, 7004102 };
			return true;
		case 7:
			skillPids = new[] { 7004201, 7004202 };
			return true;
		case 8:
			skillPids = new[] { 7004301, 7004302 };
			return true;
		case 9:
			skillPids = new[] { 7004401, 7004402 };
			return true;
		case 10:
			skillPids = new[] { 7004501, 7004502 };
			return true;
		case 11:
			skillPids = new[] { 7006101, 7006102 };
			return true;
		case 12:
			skillPids = new[] { 7006201, 7006202 };
			return true;
		default:
			skillPids = null;
			return false;
		}
	}

	public static bool IsLegacyJob4PromotionSlotConflict(int skillPid)
	{
		return (skillPid >= 430000 && skillPid <= 430999) ||
			(skillPid >= 436000 && skillPid <= 436999);
	}

	public static bool IsAscensionSkill(int skillPid)
	{
		switch (skillPid)
		{
		case 7000601:
		case 7000602:
		case 7004101:
		case 7004102:
		case 7004201:
		case 7004202:
		case 7004301:
		case 7004302:
		case 7004401:
		case 7004402:
		case 7004501:
		case 7004502:
		case 7006101:
		case 7006102:
		case 7006201:
		case 7006202:
			return true;
		default:
			return false;
		}
	}

	public static bool IsAreaSkill(int skillPid)
	{
		switch (skillPid)
		{
		case 7000601:
		case 7000602:
		case 7004102:
		case 7004202:
		case 7004302:
		case 7004402:
		case 7004502:
		case 7006102:
		case 7006202:
			return true;
		default:
			return false;
		}
	}

	public static bool TryGetUpgradeRequirements(int skillPid, int currentLevel,
		out int requiredJobLevel, out int requiredPlayerLevel, out int requiredExperience)
	{
		requiredJobLevel = 0;
		requiredPlayerLevel = 0;
		requiredExperience = 0;
		if (currentLevel < 0)
		{
			return false;
		}

		// 7000601/7000602 are the seven-rank client-native ascension skills.
		// Their exact mugong.cfg progression is retained above.
		if (skillPid == 7000601 || skillPid == 7000602)
		{
			if (currentLevel >= RequiredPlayerLevels.Length)
			{
				return false;
			}
			requiredJobLevel = RequiredJobLevels[currentLevel];
			requiredPlayerLevel = RequiredPlayerLevels[currentLevel];
			requiredExperience = RequiredExperience[currentLevel];
			return true;
		}

		// The Job14 book groups 7004101..7006202 are ten-rank skills in the
		// server contract.  Unlike 7000601/2, their per-rank base requirement is
		// carried by the native DB row (FLD_LEVEL/FLD_NEEDEXP and the two linear
		// deltas).  Keep the same deterministic formula here so a valid client
		// 0x0045 upgrade is not rejected by the old 700060x-only gate.
		int basePlayerLevel;
		int baseExperience;
		int experienceIncrement;
		int jobLevel;
		switch (skillPid)
		{
		case 7004101: basePlayerLevel = 110; baseExperience = 800000; experienceIncrement = 200000; jobLevel = 6; break;
		case 7004102: basePlayerLevel = 110; baseExperience = 1000000; experienceIncrement = 300000; jobLevel = 6; break;
		case 7004201: basePlayerLevel = 120; baseExperience = 1000000; experienceIncrement = 300000; jobLevel = 7; break;
		case 7004202: basePlayerLevel = 120; baseExperience = 1200000; experienceIncrement = 400000; jobLevel = 7; break;
		case 7004301: basePlayerLevel = 130; baseExperience = 1200000; experienceIncrement = 400000; jobLevel = 8; break;
		case 7004302: basePlayerLevel = 130; baseExperience = 1400000; experienceIncrement = 500000; jobLevel = 8; break;
		case 7004401: basePlayerLevel = 140; baseExperience = 1400000; experienceIncrement = 500000; jobLevel = 9; break;
		case 7004402: basePlayerLevel = 140; baseExperience = 1600000; experienceIncrement = 600000; jobLevel = 9; break;
		case 7004501: basePlayerLevel = 150; baseExperience = 1600000; experienceIncrement = 600000; jobLevel = 10; break;
		case 7004502: basePlayerLevel = 150; baseExperience = 1800000; experienceIncrement = 700000; jobLevel = 10; break;
		case 7006101: basePlayerLevel = 160; baseExperience = 2000000; experienceIncrement = 800000; jobLevel = 11; break;
		case 7006102: basePlayerLevel = 160; baseExperience = 2200000; experienceIncrement = 900000; jobLevel = 11; break;
		case 7006201: basePlayerLevel = 170; baseExperience = 2400000; experienceIncrement = 1000000; jobLevel = 12; break;
		case 7006202: basePlayerLevel = 170; baseExperience = 2600000; experienceIncrement = 1100000; jobLevel = 12; break;
		default: return false;
		}
		if (currentLevel >= 10)
		{
			return false;
		}
		requiredJobLevel = jobLevel;
		requiredPlayerLevel = basePlayerLevel;
		requiredExperience = baseExperience + currentLevel * experienceIncrement;
		return true;
	}

	public static bool TryGetMpCost(int skillPid, int learnedLevel, out int mpCost)
	{
		mpCost = 0;
		if (learnedLevel < 1)
		{
			return false;
		}
		if (skillPid == 7000601 || skillPid == 7000602)
		{
			if (learnedLevel > MpCosts.Length)
			{
				return false;
			}
			mpCost = MpCosts[learnedLevel - 1];
			return true;
		}

		int baseCost;
		int increment;
		switch (skillPid)
		{
		case 7004101: baseCost = 230; increment = 20; break;
		case 7004102: baseCost = 240; increment = 25; break;
		case 7004201: baseCost = 250; increment = 25; break;
		case 7004202: baseCost = 260; increment = 30; break;
		case 7004301: baseCost = 270; increment = 30; break;
		case 7004302: baseCost = 280; increment = 35; break;
		case 7004401: baseCost = 290; increment = 35; break;
		case 7004402: baseCost = 300; increment = 40; break;
		case 7004501: baseCost = 310; increment = 40; break;
		case 7004502: baseCost = 320; increment = 45; break;
		case 7006101: baseCost = 350; increment = 50; break;
		case 7006102: baseCost = 360; increment = 55; break;
		case 7006201: baseCost = 390; increment = 60; break;
		case 7006202: baseCost = 400; increment = 65; break;
		default: return false;
		}
		if (learnedLevel > 10)
		{
			return false;
		}
		mpCost = baseCost + (learnedLevel - 1) * increment;
		return true;
	}

	public static int ResolveTargetCount(int skillPid, int databaseFallback)
	{
		switch (skillPid)
		{
		case 7000601:
		case 7000602:
		case 7004302:
		case 7004402:
		case 7004502:
		case 7006102:
		case 7006202:
			return 5;
		case 7004102:
			return 3;
		case 7004202:
			return 4;
		case 7004101:
		case 7004201:
		case 7004301:
		case 7004401:
		case 7004501:
		case 7006101:
		case 7006201:
			return 1;
		default:
			return databaseFallback;
		}
	}
}
