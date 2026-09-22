namespace RxjhServer;

/// <summary>
/// V25-only guard for legacy skill rows that share Job14's numeric job id but
/// belong to the pet subsystem.  Keeping this policy independent makes the
/// compatibility rule unit-testable without constructing a live player.
/// </summary>
public static class V25Job14SkillPolicy
{
	public static bool IsLegacyPetOnlySkill(int skillPid)
	{
		return skillPid == 750100 || skillPid == 750101 || skillPid == 750102 || skillPid == 750103;
	}

	public static bool MayAutoLearnPlayerSkill(bool isV25, int playerJob, int skillPid)
	{
		return !isV25 || playerJob != 14 || !IsLegacyPetOnlySkill(skillPid);
	}
}
