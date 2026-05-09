using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class CreateWorkRecommendationDomainEvent : DomainEventBase
	{
		public int CarInspectionFindingId { get; }
		public string Description { get; }
		public WorkRecommendationPriority WorkRecommendationPriority { get; }
		public decimal EstimatedCost { get; }
		public decimal EstimatedHours { get; }
		public bool IsSafetyCritical { get; }
		
		
		public CreateWorkRecommendationDomainEvent(int carInspectionFindingId, string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, bool isSafetyCritical)
		{
			this.CarInspectionFindingId = carInspectionFindingId;
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.IsSafetyCritical = isSafetyCritical;
			
		}
	}
}

