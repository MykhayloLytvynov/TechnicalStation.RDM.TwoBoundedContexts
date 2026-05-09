namespace TechnicalStation.Core.Domain.CarInspection
{
	public enum CarInspectionStatus
	{
		Requested, // "Customer described issues"
		
		Scheduled, // "Inspection tasks created"
		
		InProgress, // "All inspection tasks completed"
		
		Rejected, // "Manager creating work recommendations"
		
		Done, // "Customer approved work and costs"
		
	}
}

