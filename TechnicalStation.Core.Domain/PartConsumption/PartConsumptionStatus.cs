namespace TechnicalStation.Core.Domain.PartConsumption
{
	public enum PartConsumptionStatus
	{
		Pending, // "Consumption recorded but not yet confirmed"
		
		Confirmed, // "Consumption confirmed with inventory"
		
		Reversed, // "Consumption was reversed/cancelled"
		
		Failed, // "Consumption failed in inventory system"
		
	}
}

