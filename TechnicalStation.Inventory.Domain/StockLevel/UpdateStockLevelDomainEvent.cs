using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class UpdateStockLevelDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int LocationId { get; }
		
		
		public UpdateStockLevelDomainEvent(int id, DateTime modifyTime, int locationId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.LocationId = locationId;
			
		}
	}
}

