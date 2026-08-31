namespace RxjhServer;

public class QuestRequiredItem
{
	private int _itemId;

	private int _itemQuantity;

	private int _npcPid;

	private int _difficulty;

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

	public int NpcPid
	{
		get
		{
			return _npcPid;
		}
		set
		{
			_npcPid = value;
		}
	}

	public int Difficulty
	{
		get
		{
			return _difficulty;
		}
		set
		{
			_difficulty = value;
		}
	}
}
