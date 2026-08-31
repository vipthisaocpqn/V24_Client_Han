namespace RxjhServer;

// Maps rows from the `装备首爆` table while keeping SQL column names unchanged.
public class FirstDropRewardRecord
{
	private int _itemId;

	private int _itemAttribute;

	private int _reward1;

	private int _reward2;

	private int _reward3;

	private int _reward4;

	private int _reward5;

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

	public int ItemAttribute
	{
		get
		{
			return _itemAttribute;
		}
		set
		{
			_itemAttribute = value;
		}
	}

	public int Reward1
	{
		get
		{
			return _reward1;
		}
		set
		{
			_reward1 = value;
		}
	}

	public int Reward2
	{
		get
		{
			return _reward2;
		}
		set
		{
			_reward2 = value;
		}
	}

	public int Reward3
	{
		get
		{
			return _reward3;
		}
		set
		{
			_reward3 = value;
		}
	}

	public int Reward4
	{
		get
		{
			return _reward4;
		}
		set
		{
			_reward4 = value;
		}
	}

	public int Reward5
	{
		get
		{
			return _reward5;
		}
		set
		{
			_reward5 = value;
		}
	}
}
