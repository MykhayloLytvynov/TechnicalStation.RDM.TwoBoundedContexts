using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Register
{
	public class RegisterCarInspectionTaskCommand : CommandBase
	{
		public int CarInspectionId { get; }
		public int WorkerId { get; }
		public string CarSystem { get; }
		public string CarSubSystem { get; }
		public string RequiredExpertise { get; }
		
		
		public RegisterCarInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionId, int workerId, string carSystem, string carSubSystem, string requiredExpertise)
		: base(connectionInfo)
		{
			this.CarInspectionId = carInspectionId;
			this.WorkerId = workerId;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			this.RequiredExpertise = requiredExpertise;
			
		}
	}
}

