using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Remove
{
	public class RemoveSupplierCommand : CommandBase
	{
		public int SupplierId { get; }
		
		
		public RemoveSupplierCommand(ConnectionInfo connectionInfo, int supplierId)
		: base(connectionInfo)
		{
			this.SupplierId = supplierId;
			
		}
	}
}

