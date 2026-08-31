namespace RxjhServer;

public class StageRewardItem
{
	private int _itemId;

	private int _itemQuantity;

	public int ItemId
	{
		get
		{
			return _itemId;
		}
		set
		{
			_itemId = value;
		}
	}

	public int ItemQuantity
	{
		get
		{
			return _itemQuantity;
		}
		set
		{
			_itemQuantity = value;
		}
	}
}
