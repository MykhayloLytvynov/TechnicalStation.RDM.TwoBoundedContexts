using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Part.Rules
{

	public class SkuCannotBeEmptyRule : IRule
	{
		string sku;
		
		
		public SkuCannotBeEmptyRule(string sku)
		{
			this.sku = sku;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(sku);
		
		public string Message => "SKU cannot be empty.";
	}
}

