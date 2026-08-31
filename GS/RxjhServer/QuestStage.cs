using System.Collections.Generic;

namespace RxjhServer;

public class QuestStage
{
	private List<QuestRequiredItem> _requiredItems;

	private List<QuestRewardItem> _rewardItems;

	private int _stageId;

	private int _npcId;

	public List<QuestRequiredItem> RequiredItems
	{
		get
		{
			return _requiredItems;
		}
		set
		{
			_requiredItems = value;
		}
	}

	public List<QuestRewardItem> RewardItems
	{
		get
		{
			return _rewardItems;
		}
		set
		{
			_rewardItems = value;
		}
	}

	public int StageId
	{
		get
		{
			return _stageId;
		}
		set
		{
			_stageId = value;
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

	public QuestStage()
	{
		_requiredItems = new List<QuestRequiredItem>();
		_rewardItems = new List<QuestRewardItem>();
	}
}
