namespace TechnicalStation.Core.Domain.PartReservation
{
	public enum PartReservationStatus
	{
		Active, // "Part is reserved for future work"
		
		Consumed, // "Part was used in work"
		
		Released, // "Reservation was cancelled"
		
		Expired, // "Reservation expired"
		
	}
}

