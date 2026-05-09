using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class UpdateOptimalStockLevelDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int OptimalStockLevel { get; }
		
		
		public UpdateOptimalStockLevelDomainEvent(int id, DateTime modifyTime, int optimalStockLevel)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.OptimalStockLevel = optimalStockLevel;
			
		}
	}
}

