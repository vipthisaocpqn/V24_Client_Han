namespace RxjhServer;

// Maps bot level reward rows while preserving the original SQL table and column names.
public class BotLevelRewardTier
{
	private int _level;

	private int _martialHonor;

	private int _ingot;

	private string _money;

	private int _equipmentSetId;

	private string _singleItem;

	private int _tier;

	public int Level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
		}
	}

	public int MartialHonor
	{
		get
		{
			return _martialHonor;
		}
		set
		{
			_martialHonor = value;
		}
	}

	public int Ingot
	{
		get
		{
			return _ingot;
		}
		set
		{
			_ingot = value;
		}
	}

	public string Money
	{
		get
		{
			return _money;
		}
		set
		{
			_money = value;
		}
	}

	public int EquipmentSetId
	{
		get
		{
			return _equipmentSetId;
		}
		set
		{
			_equipmentSetId = value;
		}
	}

	public string SingleItem
	{
		get
		{
			return _singleItem;
		}
		set
		{
			_singleItem = value;
		}
	}

	public int Tier
	{
		get
		{
			return _tier;
		}
		set
		{
			_tier = value;
		}
	}
}
