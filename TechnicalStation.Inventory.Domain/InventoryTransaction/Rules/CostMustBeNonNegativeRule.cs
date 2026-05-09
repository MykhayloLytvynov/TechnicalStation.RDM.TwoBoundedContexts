using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction.Rules
{

	public class CostMustBeNonNegativeRule : IRule
	{
		decimal unitCost;
		
		
		public CostMustBeNonNegativeRule(decimal unitCost)
		{
			this.unitCost = unitCost;
			
		}
		
		public bool IsBroken() => unitCost < 0;
		
		public string Message => "Unit cost cannot be negative.";
	}
}

