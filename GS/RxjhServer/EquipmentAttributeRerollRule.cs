namespace RxjhServer;

// Maps rows from `TBL_装备洗髓` while preserving the database schema names.
public class EquipmentAttributeRerollRule
{
	private int _attribute1Max;

	private int _attribute4Min;

	private int _type;

	private int _equipmentId;

	private int _attribute3Max;

	private int _attribute1Min;

	private int _attribute2Max;

	private int _attribute2Min;

	private int _attribute4Max;

	private int _attribute3Min;

	private int _mode;

	public int EquipmentId
	{
		get
		{
			return _equipmentId;
		}
		set
		{
			_equipmentId = value;
		}
	}

	public int Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public int Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	public int Attribute1Min
	{
		get
		{
			return _attribute1Min;
		}
		set
		{
			_attribute1Min = value;
		}
	}

	public int Attribute1Max
	{
		get
		{
			return _attribute1Max;
		}
		set
		{
			_attribute1Max = value;
		}
	}

	public int Attribute2Min
	{
		get
		{
			return _attribute2Min;
		}
		set
		{
			_attribute2Min = value;
		}
	}

	public int Attribute2Max
	{
		get
		{
			return _attribute2Max;
		}
		set
		{
			_attribute2Max = value;
		}
	}

	public int Attribute3Min
	{
		get
		{
			return _attribute3Min;
		}
		set
		{
			_attribute3Min = value;
		}
	}

	public int Attribute3Max
	{
		get
		{
			return _attribute3Max;
		}
		set
		{
			_attribute3Max = value;
		}
	}

	public int Attribute4Min
	{
		get
		{
			return _attribute4Min;
		}
		set
		{
			_attribute4Min = value;
		}
	}

	public int Attribute4Max
	{
		get
		{
			return _attribute4Max;
		}
		set
		{
			_attribute4Max = value;
		}
	}
}
