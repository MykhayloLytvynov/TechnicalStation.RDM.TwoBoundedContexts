using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Remove
{
	public class RemovePartReservationCommand : CommandBase
	{
		public int PartReservationId { get; }
		
		
		public RemovePartReservationCommand(ConnectionInfo connectionInfo, int partReservationId)
		: base(connectionInfo)
		{
			this.PartReservationId = partReservationId;
			
		}
	}
}

