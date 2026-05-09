namespace TechnicalStation.Inventory.Domain.Supply
{
	public enum SupplyStatus
	{
		Requested, // "Created but not sent to supplier"
		
		Scheduled, // "Supplier confirmed delivery date"
		
		PartiallyReceived, // "Some items received"
		
		Received, // "All items received"
		
		Cancelled, // "Order cancelled"
		
	}
}

