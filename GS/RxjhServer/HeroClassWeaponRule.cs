namespace RxjhServer;

// Maps rows from `TBL_英雄职业武器` while preserving the database schema names.
public class HeroClassWeaponRule
{
	private int _equipmentId;

	private int _job;

	private int _jobStage;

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

	public int Job
	{
		get
		{
			return _job;
		}
		set
		{
			_job = value;
		}
	}

	public int JobStage
	{
		get
		{
			return _jobStage;
		}
		set
		{
			_jobStage = value;
		}
	}
}
