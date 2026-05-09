using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.SupplyItem.Rules
{

	public class UnitCostMustBePositiveRule : IRule
	{
		decimal unitCost;
		
		
		public UnitCostMustBePositiveRule(decimal unitCost)
		{
			this.unitCost = unitCost;
			
		}
		
		public bool IsBroken() => unitCost <= 0;
		
		public string Message => "Unit cost must be positive.";
	}
}

