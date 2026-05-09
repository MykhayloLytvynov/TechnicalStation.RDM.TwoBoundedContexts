using System;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.ReceiveQuantity
{
	public class ReceiveSupplyItemQuantityCommandResult
	{
		public int SupplyItemId { get; }
		public int QuantityReceived { get; }
		public DateTime ModifyTime { get; }
		
		
		public ReceiveSupplyItemQuantityCommandResult(int supplyItemId, int quantityReceived, DateTime modifyTime)
		{
			this.SupplyItemId = supplyItemId;
			this.QuantityReceived = quantityReceived;
			this.ModifyTime = modifyTime;
			
		}
	}
}

