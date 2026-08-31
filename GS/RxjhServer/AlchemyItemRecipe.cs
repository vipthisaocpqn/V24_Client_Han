using System.Collections.Generic;

namespace RxjhServer;

// Maps alchemy recipe rows while preserving the original SQL table and column names.
public class AlchemyItemRecipe
{
	public int ItemId;

	public string ItemName;

	public int ItemQuantity;

	public List<AlchemyRequiredItem> RequiredItems;
}
