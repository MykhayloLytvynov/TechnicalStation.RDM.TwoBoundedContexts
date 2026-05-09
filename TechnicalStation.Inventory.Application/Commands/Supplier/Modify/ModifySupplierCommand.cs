using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Modify
{
	public class ModifySupplierCommand : CommandBase
	{
		public int SupplierId { get; }
		public string Name { get; }
		public string ContactPerson { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifySupplierCommand(ConnectionInfo connectionInfo, int supplierId, string name, string contactPerson, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplierId = supplierId;
			this.Name = name;
			this.ContactPerson = contactPerson;
			this.ModifyTime = modifyTime;
			
		}
	}
}

