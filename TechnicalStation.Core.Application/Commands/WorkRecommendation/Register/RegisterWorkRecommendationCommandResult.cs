using System;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Register
{
	public class RegisterWorkRecommendationCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int CarInspectionFindingId { get; }
		public string Description { get; }
		public WorkRecommendationPriority WorkRecommendationPriority { get; }
		public decimal EstimatedCost { get; }
		public decimal EstimatedHours { get; }
		public DateTime EstimatedStartDateTime { get; }
		public bool IsSafetyCritical { get; }
		
		
		public RegisterWorkRecommendationCommandResult(int id, DateTime modifyTime, int carInspectionFindingId, string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, DateTime estimatedStartDateTime, bool isSafetyCritical)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CarInspectionFindingId = carInspectionFindingId;
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.EstimatedStartDateTime = estimatedStartDateTime;
			this.IsSafetyCritical = isSafetyCritical;
			
		}
	}
}

