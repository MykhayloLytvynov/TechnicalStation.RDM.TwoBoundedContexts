using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class ReleasePartReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int ReleasedQuantity { get; }
		public DateTime ReleasedAt { get; }
		
		
		public ReleasePartReservationDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int releasedQuantity, DateTime releasedAt)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.ReleasedQuantity = releasedQuantity;
			this.ReleasedAt = releasedAt;
			
		}
	}
}

