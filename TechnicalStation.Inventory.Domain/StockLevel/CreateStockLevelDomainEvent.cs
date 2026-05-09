using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class CreateStockLevelDomainEvent : DomainEventBase
	{
		public int PartId { get; }
		public int SupplyItemId { get; }
		public int LocationId { get; }
		public int QuantityAvailable { get; }
		
		
		public CreateStockLevelDomainEvent(int partId, int supplyItemId, int locationId, int quantityAvailable)
		{
			this.PartId = partId;
			this.SupplyItemId = supplyItemId;
			this.LocationId = locationId;
			this.QuantityAvailable = quantityAvailable;
			
		}
	}
}

