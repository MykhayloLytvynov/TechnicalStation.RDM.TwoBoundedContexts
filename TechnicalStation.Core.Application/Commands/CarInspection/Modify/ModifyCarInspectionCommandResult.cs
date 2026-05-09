using System;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Modify
{
	public class ModifyCarInspectionCommandResult
	{
		public int CarInspectionId { get; }
		public DateTime ModifyTime { get; }
		public string CustomerConcerns { get; }
		public CarInspectionType CarInspectionType { get; }
		
		
		public ModifyCarInspectionCommandResult(int carInspectionId, DateTime modifyTime, string customerConcerns, CarInspectionType carInspectionType)
		{
			this.CarInspectionId = carInspectionId;
			this.ModifyTime = modifyTime;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
		}
	}
}

