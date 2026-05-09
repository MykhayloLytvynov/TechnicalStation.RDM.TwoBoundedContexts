using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class DeleteStockLevelDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteStockLevelDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

