using System.Collections.Generic;

namespace RxjhVer23;

internal interface INewWebShopAccount
{
	INewWebShopUser NewWebShopUser { get; }

	string AccountName { get; }

	int UdefineFunds { get; }

	int RxPiont { get; }

	int GiftedRxPiont { get; }

	List<INewWebShopSaleItem> PurchasedItemList { get; }
}
