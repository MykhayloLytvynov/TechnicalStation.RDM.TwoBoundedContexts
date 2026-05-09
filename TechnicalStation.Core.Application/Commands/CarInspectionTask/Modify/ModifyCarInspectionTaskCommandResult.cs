using System;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify
{
	public class ModifyCarInspectionTaskCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CarSystem { get; }
		public string CarSubSystem { get; }
		
		
		public ModifyCarInspectionTaskCommandResult(int id, DateTime modifyTime, string carSystem, string carSubSystem)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			
		}
	}
}

