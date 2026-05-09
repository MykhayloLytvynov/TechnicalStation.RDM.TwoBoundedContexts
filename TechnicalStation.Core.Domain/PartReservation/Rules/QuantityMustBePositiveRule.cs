using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.PartReservation.Rules
{

	public class QuantityMustBePositiveRule : IRule
	{
		int quantity;
		
		
		public QuantityMustBePositiveRule(int quantity)
		{
			this.quantity = quantity;
			
		}
		
		public bool IsBroken() => quantity <= 0;
		
		public string Message => "Quantity must be positive.";
	}
}

