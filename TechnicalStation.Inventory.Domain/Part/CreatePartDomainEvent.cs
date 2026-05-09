using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class CreatePartDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Sku { get; }
		public string Name { get; }
		public string Description { get; }
		public string Manufacturer { get; }
		public string Category { get; }
		public int ReorderThreshold { get; }
		public int OptimalStockLevel { get; }
		public bool IsActive { get; }
		
		
		public CreatePartDomainEvent(int id, DateTime modifyTime, string sku, string name, string description, string manufacturer, string category, int reorderThreshold, int optimalStockLevel, bool isActive)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Sku = sku;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			this.ReorderThreshold = reorderThreshold;
			this.OptimalStockLevel = optimalStockLevel;
			this.IsActive = isActive;
			
		}
	}
}

