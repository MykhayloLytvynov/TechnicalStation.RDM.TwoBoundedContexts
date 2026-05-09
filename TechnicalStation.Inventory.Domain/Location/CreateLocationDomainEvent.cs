using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Location
{
	public class CreateLocationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Code { get; }
		public string Name { get; }
		public string Description { get; }
		public LocationType LocationType { get; }
		public string Address { get; }
		public bool IsActive { get; }
		
		
		public CreateLocationDomainEvent(int id, DateTime modifyTime, string code, string name, string description, LocationType locationType, string address, bool isActive)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Code = code;
			this.Name = name;
			this.Description = description;
			this.LocationType = locationType;
			this.Address = address;
			this.IsActive = isActive;
			
		}
	}
}

