using System;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ModifyRequiredExpertise
{
	public class ModifyCarInspectionTaskRequiredExpertiseCommandResult
	{
		public int CarInspectionTaskId { get; }
		public DateTime ModifyTime { get; }
		public string RequiredExpertise { get; }
		
		
		public ModifyCarInspectionTaskRequiredExpertiseCommandResult(int carInspectionTaskId, DateTime modifyTime, string requiredExpertise)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ModifyTime = modifyTime;
			this.RequiredExpertise = requiredExpertise;
			
		}
	}
}

