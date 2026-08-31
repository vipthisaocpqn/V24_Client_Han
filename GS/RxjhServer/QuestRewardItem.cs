namespace RxjhServer;

public class QuestRewardItem
{
	private int _itemId;

	private int _itemQuantity;

	private int _isBound;

	private int _rewardType;

	private int _duration;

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

	public int IsBound
	{
		get
		{
			return _isBound;
		}
		set
		{
			_isBound = value;
		}
	}

	public int RewardType
	{
		get
		{
			return _rewardType;
		}
		set
		{
			_rewardType = value;
		}
	}

	public int Duration
	{
		get
		{
			return _duration;
		}
		set
		{
			_duration = value;
		}
	}
}
