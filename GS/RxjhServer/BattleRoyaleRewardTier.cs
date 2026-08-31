namespace RxjhServer;

// Maps battle royale reward rows while preserving the original SQL table and column names.
public class BattleRoyaleRewardTier
{
	private int _ranking;

	private int _placement;

	private int _diamond;

	private int _martialHonor;

	private int _ingot;

	private string _money;

	private int _equipmentSetId;

	private string _singleItem;

	public int Ranking
	{
		get
		{
			return _ranking;
		}
		set
		{
			_ranking = value;
		}
	}

	public int Placement
	{
		get
		{
			return _placement;
		}
		set
		{
			_placement = value;
		}
	}

	public int Diamond
	{
		get
		{
			return _diamond;
		}
		set
		{
			_diamond = value;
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
}
