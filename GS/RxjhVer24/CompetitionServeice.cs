namespace RxjhVer23;

public class CompetitionServeice
{
	public static ICompetitionServeice Create(ICompetitionWorld world, int maxParticipants)
	{
		return new ExtremeArena(world, maxParticipants);
	}
}
