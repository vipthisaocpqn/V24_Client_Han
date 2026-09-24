namespace RxjhServer;

/// <summary>
/// Client/YBi-derived mapping between the V25 Job14 martial-book items and
/// the exact skill entries unlocked by each book.  Ascension books unlock a
/// group (two children), not one repeated skill PID.
/// </summary>
public static class V25Job14MartialBookPolicy
{
	public static bool TryGetSkillGroup(int itemPid, out int[] skillPids)
	{
		switch (itemPid)
		{
		case 1000002211:
			skillPids = new int[1] { 7000405 };
			return true;
		case 1000002212:
			skillPids = new int[1] { 7000406 };
			return true;
		case 1000002213:
			skillPids = new int[1] { 7000407 };
			return true;
		case 1000002214:
			skillPids = new int[2] { 7000601, 7000602 };
			return true;
		case 1000002215:
			skillPids = new int[2] { 7004101, 7004102 };
			return true;
		case 1000002216:
			skillPids = new int[2] { 7004201, 7004202 };
			return true;
		case 1000002217:
			skillPids = new int[2] { 7004301, 7004302 };
			return true;
		case 1000002218:
			skillPids = new int[2] { 7004401, 7004402 };
			return true;
		case 1000002219:
			skillPids = new int[2] { 7004501, 7004502 };
			return true;
		case 1000002220:
			skillPids = new int[2] { 7006101, 7006102 };
			return true;
		case 1000002221:
			skillPids = new int[2] { 7006201, 7006202 };
			return true;
		default:
			skillPids = null;
			return false;
		}
	}
}
