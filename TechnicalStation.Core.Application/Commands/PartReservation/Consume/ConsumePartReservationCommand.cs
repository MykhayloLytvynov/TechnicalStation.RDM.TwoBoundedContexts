using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Consume
{
	public class ConsumePartReservationCommand : CommandBase
	{
		public int PartReservationId { get; }
		public int Quantity { get; }
		public DateTime ConsumedAt { get; }
		public DateTime ModifyTime { get; }
		
		
		public ConsumePartReservationCommand(ConnectionInfo connectionInfo, int partReservationId, int quantity, DateTime consumedAt, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartReservationId = partReservationId;
			this.Quantity = quantity;
			this.ConsumedAt = consumedAt;
			this.ModifyTime = modifyTime;
			
		}
	}
}

