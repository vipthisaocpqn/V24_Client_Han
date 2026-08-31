using System;
using System.Collections.Generic;

namespace RxjhServer;

public class QuestDefinition
{
	private string _questName;

	private 坐标类 _npcCoordinates;

	private List<QuestStage> _stages;

	private int _任务ID;

	private int _requiredLevel;

	private int _npcId;

	private int _stageCount;

	private int _alignmentRequirement;

	private int _jobId;

	private int _questSwitch;

	private int _questType;

	private byte[] _questStateBytes;

	private string _npcName;

	private bool _isAccountDaily;

	private int _requiredStatusItemId;

	private int _requiredItemId;

	private int _requiredItemQuantity;

	private bool _isPartyRewardEnabled;

	public byte[] QuestStateBytes
	{
		get
		{
			return _questStateBytes;
		}
		set
		{
			_questStateBytes = value;
		}
	}

	public int ActiveQuestId
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(_questStateBytes, 0, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, _questStateBytes, 0, 2);
		}
	}

	public int ActiveStageId
	{
		get
		{
			byte[] array = new byte[2];
			Buffer.BlockCopy(_questStateBytes, 2, array, 0, 2);
			return BitConverter.ToInt16(array, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, _questStateBytes, 2, 2);
		}
	}

	public int QuestSwitch
	{
		get
		{
			return _questSwitch;
		}
		set
		{
			_questSwitch = value;
		}
	}

	public int QuestType
	{
		get
		{
			return _questType;
		}
		set
		{
			_questType = value;
		}
	}

	public int QuestId
	{
		get
		{
			return _任务ID;
		}
		set
		{
			_任务ID = value;
		}
	}

	public string QuestName
	{
		get
		{
			return _questName;
		}
		set
		{
			_questName = value;
		}
	}

	public int RequiredLevel
	{
		get
		{
			return _requiredLevel;
		}
		set
		{
			_requiredLevel = value;
		}
	}

	public int AlignmentRequirement
	{
		get
		{
			return _alignmentRequirement;
		}
		set
		{
			_alignmentRequirement = value;
		}
	}

	public int JobId
	{
		get
		{
			return _jobId;
		}
		set
		{
			_jobId = value;
		}
	}

	public 坐标类 NpcCoordinates
	{
		get
		{
			return _npcCoordinates;
		}
		set
		{
			_npcCoordinates = value;
		}
	}

	public int NpcId
	{
		get
		{
			return _npcId;
		}
		set
		{
			_npcId = value;
		}
	}

	public string NpcName
	{
		get
		{
			return _npcName;
		}
		set
		{
			_npcName = value;
		}
	}

	public int StageCount
	{
		get
		{
			return _stageCount;
		}
		set
		{
			_stageCount = value;
		}
	}

	public List<QuestStage> Stages
	{
		get
		{
			return _stages;
		}
		set
		{
			_stages = value;
		}
	}

	public bool IsAccountDaily
	{
		get
		{
			return _isAccountDaily;
		}
		set
		{
			_isAccountDaily = value;
		}
	}

	public int RequiredStatusItemId
	{
		get
		{
			return _requiredStatusItemId;
		}
		set
		{
			_requiredStatusItemId = value;
		}
	}

	public int RequiredItemId
	{
		get
		{
			return _requiredItemId;
		}
		set
		{
			_requiredItemId = value;
		}
	}

	public int RequiredItemQuantity
	{
		get
		{
			return _requiredItemQuantity;
		}
		set
		{
			_requiredItemQuantity = value;
		}
	}

	public bool IsPartyRewardEnabled
	{
		get
		{
			return _isPartyRewardEnabled;
		}
		set
		{
			_isPartyRewardEnabled = value;
		}
	}

	public QuestDefinition(byte[] byte_0)
	{
		_questName = string.Empty;
		_npcCoordinates = new 坐标类();
		_stages = new List<QuestStage>();
		QuestStateBytes = byte_0;
	}

	public QuestDefinition()
	{
		_questName = string.Empty;
		_npcCoordinates = new 坐标类();
		_stages = new List<QuestStage>();
		QuestStateBytes = new byte[30];
	}

	public static QuestDefinition GetByQuestId(int int_8)
	{
		foreach (QuestDefinition value in World.任务list.Values)
		{
			if (value.QuestId == int_8)
			{
				return value;
			}
		}
		return null;
	}

	public QuestStage GetStageById(int stageId)
	{
		try
		{
			foreach (QuestStage item in Stages)
			{
				if (item.StageId == stageId)
				{
					return item;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}
}
