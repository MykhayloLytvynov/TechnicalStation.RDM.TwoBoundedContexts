using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Register
{
	public class RegisterCarInspectionFindingCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public string Component { get; }
		public ComponentCondition ComponentCondition { get; }
		public string Notes { get; }
		public string Measurements { get; }
		
		
		public RegisterCarInspectionFindingCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.Component = component;
			this.ComponentCondition = componentCondition;
			this.Notes = notes;
			this.Measurements = measurements;
			
		}
	}
}

