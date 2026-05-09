using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Register
{
	public class RegisterPartReservationCommand : CommandBase
	{
		public int StockLevelId { get; }
		public int PartId { get; }
		public int WorkId { get; }
		public int Quantity { get; }
		public DateTime ReservedAt { get; }
		public DateTime ReservedUntil { get; }
		public int WorkerId { get; }
		public string Description { get; }
		
		
		public RegisterPartReservationCommand(ConnectionInfo connectionInfo, int stockLevelId, int partId, int workId, int quantity, DateTime reservedAt, DateTime reservedUntil, int workerId, string description)
		: base(connectionInfo)
		{
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ReservedAt = reservedAt;
			this.ReservedUntil = reservedUntil;
			this.WorkerId = workerId;
			this.Description = description;
			
		}
	}
}

