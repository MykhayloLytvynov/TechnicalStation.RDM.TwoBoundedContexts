using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class UpdatePartDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Name { get; }
		public string Description { get; }
		public string Manufacturer { get; }
		public string Category { get; }
		
		
		public UpdatePartDomainEvent(int id, DateTime modifyTime, string name, string description, string manufacturer, string category)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			
		}
	}
}

