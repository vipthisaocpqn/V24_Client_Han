namespace RxjhVer23;

public interface INewWebShopService
{
	void ReloadSaleItemAndCustomMenu();

	void OnProcessFullPacket(INewWebShopUser user, byte[] fullPacket);

	void OnUserExit(INewWebShopUser user);
}
