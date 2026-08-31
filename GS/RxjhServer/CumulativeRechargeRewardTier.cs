namespace RxjhServer;

// Maps rows from `累计充值称号` while preserving the database schema names.
public class CumulativeRechargeRewardTier
{
	private int _maximumRecharge;

	private int _health;

	private int _attack;

	private int _defense;

	private int _tier;

	private int _minimumRecharge;

	private int _rewardPackageId;

	private int _messageColor;

	private int _combatPower;

	private string _customPrefix;

	private string _loginMessage;

	public int MinimumRecharge
	{
		get
		{
			return _minimumRecharge;
		}
		set
		{
			_minimumRecharge = value;
		}
	}

	public int MaximumRecharge
	{
		get
		{
			return _maximumRecharge;
		}
		set
		{
			_maximumRecharge = value;
		}
	}

	public int RewardPackageId
	{
		get
		{
			return _rewardPackageId;
		}
		set
		{
			_rewardPackageId = value;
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

	public int Defense
	{
		get
		{
			return _defense;
		}
		set
		{
			_defense = value;
		}
	}

	public int Attack
	{
		get
		{
			return _attack;
		}
		set
		{
			_attack = value;
		}
	}

	public int Health
	{
		get
		{
			return _health;
		}
		set
		{
			_health = value;
		}
	}

	public int CombatPower
	{
		get
		{
			return _combatPower;
		}
		set
		{
			_combatPower = value;
		}
	}

	public int MessageColor
	{
		get
		{
			return _messageColor;
		}
		set
		{
			_messageColor = value;
		}
	}

	public string CustomPrefix
	{
		get
		{
			return _customPrefix;
		}
		set
		{
			_customPrefix = value;
		}
	}

	public string LoginMessage
	{
		get
		{
			return _loginMessage;
		}
		set
		{
			_loginMessage = value;
		}
	}

	public static string GetTitleName(int minimumRecharge)
	{
		foreach (CumulativeRechargeRewardTier value in World.累计充值称号.Values)
		{
			if (value.MinimumRecharge == minimumRecharge)
			{
				return value.CustomPrefix;
			}
		}
		return string.Empty;
	}
}
