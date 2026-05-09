using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supplier.Rules
{

	public class WebsiteCannotBeEmptyRule : IRule
	{
		string website;
		
		
		public WebsiteCannotBeEmptyRule(string website)
		{
			this.website = website;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(website);
		
		public string Message => "Website cannot be empty.";
	}
}

