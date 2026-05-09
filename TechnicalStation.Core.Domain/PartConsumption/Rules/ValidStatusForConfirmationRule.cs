using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.PartConsumption.Rules
{

	public class ValidStatusForConfirmationRule : IRule
	{
		PartConsumptionStatus status;
		
		
		public ValidStatusForConfirmationRule(PartConsumptionStatus status)
		{
			this.status = status;
			
		}
		
		public bool IsBroken() => status != PartConsumptionStatus.Pending;
		
		public string Message => "Only pending consumptions can be confirmed.";
	}
}

