using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.ReceiveQuantity
{
	public class ReceiveSupplyItemQuantityCommand : CommandBase
	{
		public int SupplyItemId { get; }
		public int Quantity { get; }
		public DateTime ModifyTime { get; }
		
		
		public ReceiveSupplyItemQuantityCommand(ConnectionInfo connectionInfo, int supplyItemId, int quantity, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyItemId = supplyItemId;
			this.Quantity = quantity;
			this.ModifyTime = modifyTime;
			
		}
	}
}

