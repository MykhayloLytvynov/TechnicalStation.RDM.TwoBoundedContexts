using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class ReversePartConsumptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int Quantity { get; }
		public DateTime ReversedAt { get; }
		public string Reason { get; }
		
		
		public ReversePartConsumptionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int quantity, DateTime reversedAt, string reason)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ReversedAt = reversedAt;
			this.Reason = reason;
			
		}
	}
}

