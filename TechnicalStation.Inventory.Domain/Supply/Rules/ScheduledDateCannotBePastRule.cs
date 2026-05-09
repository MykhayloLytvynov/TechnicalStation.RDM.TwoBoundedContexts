using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supply.Rules
{

	public class ScheduledDateCannotBePastRule : IRule
	{
		DateTime scheduledDeliveryDate;
		
		
		public ScheduledDateCannotBePastRule(DateTime scheduledDeliveryDate)
		{
			this.scheduledDeliveryDate = scheduledDeliveryDate;
			
		}
		
		public bool IsBroken() => scheduledDeliveryDate < DateTime.UtcNow;
		
		public string Message => "Scheduled delivery date cannot be in the past.";
	}
}

