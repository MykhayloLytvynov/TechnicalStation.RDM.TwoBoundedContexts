using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class UpdatePartOptimalStockLevelDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int OptimalStockLevel { get; }
		
		
		public UpdatePartOptimalStockLevelDomainEvent(int id, DateTime modifyTime, int optimalStockLevel)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.OptimalStockLevel = optimalStockLevel;
			
		}
	}
}

