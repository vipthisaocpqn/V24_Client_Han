namespace RxjhServer;

internal class CreateIdService
{
	private static int BaseConn_Id = 10000;

	public static int GetUserConnId()
	{
		return ++BaseConn_Id;
	}
}
