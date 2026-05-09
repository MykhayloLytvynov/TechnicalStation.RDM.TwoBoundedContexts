using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class ConsumePartReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int ConsumedQuantity { get; }
		public DateTime ConsumedAt { get; }
		
		
		public ConsumePartReservationDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int consumedQuantity, DateTime consumedAt)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.ConsumedQuantity = consumedQuantity;
			this.ConsumedAt = consumedAt;
			
		}
	}
}

