using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.StockLevel.Rules
{

	public class AvailableCannotBeNegativeRule : IRule
	{
		int quantityAvailable;
		
		
		public AvailableCannotBeNegativeRule(int quantityAvailable)
		{
			this.quantityAvailable = quantityAvailable;
			
		}
		
		public bool IsBroken() => quantityAvailable < 0;
		
		public string Message => "Available quantity cannot be negative.";
	}
}

