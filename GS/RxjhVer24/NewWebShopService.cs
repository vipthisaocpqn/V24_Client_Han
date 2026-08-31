namespace RxjhVer23;

public static class NewWebShopService
{
	public static INewWebShopService Create(int serverId, int serverGroupId, string webShopURL, SqlConnectInfo sqlConnectInfo)
	{
		return new NewWebShop(serverId, serverGroupId, webShopURL, SqlConnectInfo.GetSqlConnectString(sqlConnectInfo));
	}
}
