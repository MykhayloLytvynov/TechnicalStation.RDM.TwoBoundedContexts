using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ModifyRequiredExpertise
{
	public class ModifyCarInspectionTaskRequiredExpertiseCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public string RequiredExpertise { get; }
		public DateTime TimeStamp { get; }
		
		
		public ModifyCarInspectionTaskRequiredExpertiseCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, string requiredExpertise, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.RequiredExpertise = requiredExpertise;
			this.TimeStamp = timeStamp;
			
		}
	}
}

