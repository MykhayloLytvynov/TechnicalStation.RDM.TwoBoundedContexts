namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public enum InventoryTransactionType
	{
		Reservation, // "Part reserved for work"
		
		Consumption, // "Part consumed in work"
		
		Release, // "Reservation released/cancelled"
		
		Adjustment, // "Manual stock adjustment"
		
		Transfer, // "Stock transferred between locations"
		
		Receipt, // "Stock received from supplier"
		
	}
}

