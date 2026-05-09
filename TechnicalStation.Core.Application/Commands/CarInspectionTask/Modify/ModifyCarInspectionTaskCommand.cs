using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify
{
	public class ModifyCarInspectionTaskCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public string CarSystem { get; }
		public string CarSubSystem { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyCarInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, string carSystem, string carSubSystem, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			this.ModifyTime = modifyTime;
			
		}
	}
}

