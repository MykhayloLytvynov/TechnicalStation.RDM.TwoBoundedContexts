using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.StockLevel.Rules
{

	public class ReservedCannotExceedAvailableRule : IRule
	{
		int quantityReserved;
		int quantityAvailable;
		
		
		public ReservedCannotExceedAvailableRule(int quantityReserved, int quantityAvailable)
		{
			this.quantityReserved = quantityReserved;
			this.quantityAvailable = quantityAvailable;
			
		}
		
		public bool IsBroken() => quantityReserved > quantityAvailable;
		
		public string Message => "Reserved quantity cannot exceed available quantity.";
	}
}

