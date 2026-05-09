using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.SupplyItem.Rules
{

	public class ExpiryAfterManufactureRule : IRule
	{
		DateTime expiryDate;
		DateTime manufactureDate;
		
		
		public ExpiryAfterManufactureRule(DateTime expiryDate, DateTime manufactureDate)
		{
			this.expiryDate = expiryDate;
			this.manufactureDate = manufactureDate;
			
		}
		
		public bool IsBroken() => expiryDate <= manufactureDate;
		
		public string Message => "Expiry date must be after manufacture date.";
	}
}

