using System.Collections.Generic;

namespace RxjhVer23;

public interface ICompetitionWorld
{
	List<ICompetitionPlayer> GetOnlinePlayerList();
}
