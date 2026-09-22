namespace RxjhServer;

/// <summary>
/// V25-only guard for legacy skill rows that share Job14's numeric job id but
/// belong to the pet subsystem.  Keeping this policy independent makes the
/// compatibility rule unit-testable without constructing a live player.
/// </summary>
public static class V25Job14SkillPolicy
{
	private const int LegacyBaseAttackCooldownMs = 1500;
	private const int V25Job14BaseAttackCooldownMs = 1000;

	public static bool IsLegacyPetOnlySkill(int skillPid)
	{
		return skillPid == 750100 || skillPid == 750101 || skillPid == 750102 || skillPid == 750103;
	}

	public static bool MayAutoLearnPlayerSkill(bool isV25, int playerJob, int skillPid)
	{
		return !isV25 || playerJob != 14 || !IsLegacyPetOnlySkill(skillPid);
	}

	/// <summary>
	/// The legacy 1500 ms gate predates V25 and masks the per-skill FLD_TIME
	/// values.  Native Job14 V25 skills use a 1000 ms floor; the existing
	/// FLD_TIME check still applies afterwards (for example 1250/1320 ms).
	/// This does not alter the roughly one-second combat confirmation/effect
	/// timer, which is a separate wire contract verified against remote V25.
	/// </summary>
	public static int ResolveBaseAttackCooldownMs(bool isV25, int playerJob, bool isNativeJob14MartialSkill)
	{
		return isV25 && playerJob == 14 && isNativeJob14MartialSkill
			? V25Job14BaseAttackCooldownMs
			: LegacyBaseAttackCooldownMs;
	}
}
