using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.PartReservation.Rules
{

	public class ReservationNotExpiredRule : IRule
	{
		DateTime reservedUntil;
		PartReservationStatus status;
		
		
		public ReservationNotExpiredRule(DateTime reservedUntil, PartReservationStatus status)
		{
			this.reservedUntil = reservedUntil;
			this.status = status;
			
		}
		
		public bool IsBroken() => status == PartReservationStatus.Active && DateTime.UtcNow > reservedUntil;
		
		public string Message => "Reservation has expired.";
	}
}

