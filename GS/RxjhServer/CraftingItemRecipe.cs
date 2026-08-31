using System.Collections.Concurrent;
using System.Collections.Generic;

namespace RxjhServer;

// Maps crafting recipe rows while preserving the original SQL table and column names.
public class CraftingItemRecipe
{
	public List<CraftingRequiredItem> RequiredItems = new List<CraftingRequiredItem>();

	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	public int CraftType;

	public int CraftLevel;

	public int RequiredVitalEnergy;

	public int SuccessRate;

	public static ConcurrentDictionary<int, CraftingItemRecipe> GetAvailableRecipes(int craftType, int craftLevel)
	{
		ConcurrentDictionary<int, CraftingItemRecipe> concurrentDictionary = new ConcurrentDictionary<int, CraftingItemRecipe>();
		foreach (CraftingItemRecipe value in World.制作物品列表.Values)
		{
			if ((value.CraftType == craftType || value.CraftType == 4) && craftLevel >= value.CraftLevel)
			{
				concurrentDictionary.TryAdd(value.ItemId, value);
			}
		}
		return concurrentDictionary;
	}
}
