using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Location
{
	public class UpdateLocationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Name { get; }
		public string Description { get; }
		public string Address { get; }
		
		
		public UpdateLocationDomainEvent(int id, DateTime modifyTime, string name, string description, string address)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Name = name;
			this.Description = description;
			this.Address = address;
			
		}
	}
}

