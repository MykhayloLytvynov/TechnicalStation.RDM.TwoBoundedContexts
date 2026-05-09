namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public enum WorkRecommendationStatus
	{
		Recommended, // "Created by manager and shown to customer"
		
		Approved, // "Customer approved"
		
		Rejected, // "Customer declined"
		
		ConvertedToWork, // "Work created from this recommendation"
		
		Completed, // "Work completed (if we want to track)"
		
	}
}

