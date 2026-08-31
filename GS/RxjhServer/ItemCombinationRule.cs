using System.Collections.Generic;

namespace RxjhServer;

// Maps item-combination rows while preserving the original SQL table and column names.
public class ItemCombinationRule
{
	public int ItemId;

	public int NpcId;

	public string ItemName;

	public Dictionary<int, int> RequiredItems = new Dictionary<int, int>();

	public static ItemCombinationRule GetByNpcId(int npcId)
	{
		foreach (ItemCombinationRule item in World.Daoj)
		{
			if (item.NpcId == npcId)
			{
				return item;
			}
		}
		return null;
	}

	public ItemCombinationRule(int npcId, int itemId, string requiredItems)
	{
		ItemId = itemId;
		NpcId = npcId;
		RequiredItems.Clear();
		if (requiredItems.Length <= 0)
		{
			return;
		}
		string[] array = requiredItems.Split('/');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length > 0)
			{
				string[] array3 = text.Split(',');
				if (array3.Length > 1)
				{
					int key = int.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					RequiredItems.Add(key, value);
				}
			}
		}
	}
}
