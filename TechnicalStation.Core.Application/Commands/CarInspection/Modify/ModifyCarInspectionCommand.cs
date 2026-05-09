using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Modify
{
	public class ModifyCarInspectionCommand : CommandBase
	{
		public int CarInspectionId { get; }
		public string CustomerConcerns { get; }
		public CarInspectionType CarInspectionType { get; }
		public DateTime TimeStamp { get; }
		
		
		public ModifyCarInspectionCommand(ConnectionInfo connectionInfo, int carInspectionId, string customerConcerns, CarInspectionType carInspectionType, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionId = carInspectionId;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			this.TimeStamp = timeStamp;
			
		}
	}
}

