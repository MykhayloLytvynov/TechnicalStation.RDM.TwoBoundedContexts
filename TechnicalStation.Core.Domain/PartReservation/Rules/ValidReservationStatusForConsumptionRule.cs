using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.PartReservation.Rules
{

	public class ValidReservationStatusForConsumptionRule : IRule
	{
		PartReservationStatus status;
		
		
		public ValidReservationStatusForConsumptionRule(PartReservationStatus status)
		{
			this.status = status;
			
		}
		
		public bool IsBroken() => status != PartReservationStatus.Active;
		
		public string Message => "Only active reservations can be consumed.";
	}
}

