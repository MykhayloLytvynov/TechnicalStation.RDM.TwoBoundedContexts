namespace TechnicalStation.Core.Domain.CarInspectionFinding
{
	public enum ComponentCondition
	{
		Good, // "Any works are not required"
		
		Worn, // "Requires repair"
		
		Damaged, // "Not safety"
		
		Failed, // "Critical state"
		
	}
}

