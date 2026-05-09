using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Part.Rules
{

	public class OptimalStockMustBeGreaterThanReorderRule : IRule
	{
		int optimalStockLevel;
		int reorderThreshold;
		
		
		public OptimalStockMustBeGreaterThanReorderRule(int optimalStockLevel, int reorderThreshold)
		{
			this.optimalStockLevel = optimalStockLevel;
			this.reorderThreshold = reorderThreshold;
			
		}
		
		public bool IsBroken() => optimalStockLevel <= reorderThreshold;
		
		public string Message => "Optimal stock level must be greater than reorder threshold.";
	}
}

