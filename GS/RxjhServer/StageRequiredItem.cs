namespace RxjhServer;

public class StageRequiredItem
{
	private int _monsterId;

	private int _itemId;

	private int _totalItemCount;

	private int _requiredQuantity;

	public int MonsterId
	{
		get
		{
			return _monsterId;
		}
		set
		{
			_monsterId = value;
		}
	}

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

	public int TotalItemCount
	{
		get
		{
			return _totalItemCount;
		}
		set
		{
			_totalItemCount = value;
		}
	}

	public int RequiredQuantity
	{
		get
		{
			return _requiredQuantity;
		}
		set
		{
			_requiredQuantity = value;
		}
	}
}
