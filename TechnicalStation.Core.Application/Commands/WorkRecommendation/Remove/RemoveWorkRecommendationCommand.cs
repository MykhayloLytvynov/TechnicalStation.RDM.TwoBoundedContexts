using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Remove
{
	public class RemoveWorkRecommendationCommand : CommandBase
	{
		public int WorkRecommendationId { get; }
		
		
		public RemoveWorkRecommendationCommand(ConnectionInfo connectionInfo, int workRecommendationId)
		: base(connectionInfo)
		{
			this.WorkRecommendationId = workRecommendationId;
			
		}
	}
}

