using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Register
{
	public class RegisterWorkRecommendationCommand : CommandBase
	{
		public int CarInspectionFindingId { get; }
		public string Description { get; }
		public WorkRecommendationPriority WorkRecommendationPriority { get; }
		public decimal EstimatedCost { get; }
		public decimal EstimatedHours { get; }
		public DateTime EstimatedStartDateTime { get; }
		public bool IsSafetyCritical { get; }
		
		
		public RegisterWorkRecommendationCommand(ConnectionInfo connectionInfo, int carInspectionFindingId, string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, DateTime estimatedStartDateTime, bool isSafetyCritical)
		: base(connectionInfo)
		{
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

