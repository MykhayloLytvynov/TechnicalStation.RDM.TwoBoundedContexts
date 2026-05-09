using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Location
{
	public class UpdateLocationCodeDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Code { get; }
		
		
		public UpdateLocationCodeDomainEvent(int id, DateTime modifyTime, string code)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Code = code;
			
		}
	}
}

