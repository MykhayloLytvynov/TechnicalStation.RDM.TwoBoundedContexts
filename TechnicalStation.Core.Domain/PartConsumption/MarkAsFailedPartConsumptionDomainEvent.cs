using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class MarkAsFailedPartConsumptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int Quantity { get; }
		public string FailureReason { get; }
		
		
		public MarkAsFailedPartConsumptionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int quantity, string failureReason)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.FailureReason = failureReason;
			
		}
	}
}

