using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class CreatePartReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int PartId { get; }
		public int Quantity { get; }
		public int WorkerId { get; }
		
		
		public CreatePartReservationDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int partId, int quantity, int workerId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.PartId = partId;
			this.Quantity = quantity;
			this.WorkerId = workerId;
			
		}
	}
}

