namespace RxjhServer;

/// <summary>
/// Keeps the V25 Job14 monster-attack range override isolated from the
/// legacy V24 job switch.  The V25 client issues valid Job14 attack requests
/// beyond the legacy melee default (80), while the existing ranged contract
/// is configured separately (200 in the canonical runtime config).
/// </summary>
public static class V25Job14CombatRangePolicy
{
	public static bool UsesV25Job14Range(bool isV25, int playerJob)
	{
		return isV25 && playerJob == 14;
	}

	public static double ResolveMonsterAttackRange(bool isV25, int playerJob,
		double legacyDefaultRange, double configuredRangedRange)
	{
		return UsesV25Job14Range(isV25, playerJob)
			? configuredRangedRange
			: legacyDefaultRange;
	}
}
