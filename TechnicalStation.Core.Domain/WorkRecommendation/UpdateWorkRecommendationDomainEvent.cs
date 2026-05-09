using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class UpdateWorkRecommendationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int CarInspectionFindingId { get; }
		public string Description { get; }
		public WorkRecommendationPriority WorkRecommendationPriority { get; }
		public decimal EstimatedCost { get; }
		public decimal EstimatedHours { get; }
		public bool IsSafetyCritical { get; }
		
		
		public UpdateWorkRecommendationDomainEvent(int id, DateTime modifyTime, int carInspectionFindingId, string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, bool isSafetyCritical)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CarInspectionFindingId = carInspectionFindingId;
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.IsSafetyCritical = isSafetyCritical;
			
		}
	}
}

