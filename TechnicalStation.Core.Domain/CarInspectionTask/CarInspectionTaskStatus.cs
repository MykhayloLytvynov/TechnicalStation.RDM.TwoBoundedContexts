namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public enum CarInspectionTaskStatus
	{
		Requested, // "Customer described issues"
		
		Scheduled, // "Assigned scheduledDate, worker and required expertise"
		
		InProgress, // "Actual start date"
		
		Rejected, // "Actual finish date"
		
		Done, // "Actual finish date"
		
	}
}

