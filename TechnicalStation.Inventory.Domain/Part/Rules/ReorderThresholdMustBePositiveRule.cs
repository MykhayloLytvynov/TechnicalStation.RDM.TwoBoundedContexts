using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Part.Rules
{

	public class ReorderThresholdMustBePositiveRule : IRule
	{
		int reorderThreshold;
		
		
		public ReorderThresholdMustBePositiveRule(int reorderThreshold)
		{
			this.reorderThreshold = reorderThreshold;
			
		}
		
		public bool IsBroken() => reorderThreshold < 0;
		
		public string Message => "Reorder threshold must be positive or zero.";
	}
}

