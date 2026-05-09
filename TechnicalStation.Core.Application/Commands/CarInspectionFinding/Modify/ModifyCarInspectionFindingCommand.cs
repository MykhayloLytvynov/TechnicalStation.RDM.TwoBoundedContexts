using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Modify
{
	public class ModifyCarInspectionFindingCommand : CommandBase
	{
		public int Id { get; }
		public int CarInspectionTaskId { get; }
		public string Component { get; }
		public ComponentCondition ComponentCondition { get; }
		public string Notes { get; }
		public string Measurements { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyCarInspectionFindingCommand(ConnectionInfo connectionInfo, int id, int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.Id = id;
			this.CarInspectionTaskId = carInspectionTaskId;
			this.Component = component;
			this.ComponentCondition = componentCondition;
			this.Notes = notes;
			this.Measurements = measurements;
			this.ModifyTime = modifyTime;
			
		}
	}
}

