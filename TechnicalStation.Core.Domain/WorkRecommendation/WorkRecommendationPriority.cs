namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public enum WorkRecommendationPriority
	{
		Deferred, // "Can wait for next service"
		
		Routine, // "Normal maintenance"
		
		Recommended, // "Should be done soon"
		
		Important, // "Affects performance/reliability"
		
		SafetyCritical, // "Immediate safety concern"
		
		Urgent, // "Needs immediate attention"
		
	}
}

