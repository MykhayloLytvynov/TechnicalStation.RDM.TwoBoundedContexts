using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.AssignToWork
{
	public class AssignToWorkPartReservationCommand : CommandBase
	{
		public int PartReservationId { get; }
		public int WorkId { get; }
		public DateTime ModifyTime { get; }
		
		
		public AssignToWorkPartReservationCommand(ConnectionInfo connectionInfo, int partReservationId, int workId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartReservationId = partReservationId;
			this.WorkId = workId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

