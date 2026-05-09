using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class MarkAsExpiredPartReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		
		
		public MarkAsExpiredPartReservationDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			
		}
	}
}

