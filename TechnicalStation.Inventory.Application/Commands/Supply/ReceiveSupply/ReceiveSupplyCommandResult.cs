using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ReceiveSupply
{
	public class ReceiveSupplyCommandResult
	{
		public int SupplyId { get; }
		public DateTime ActualDeliveryDate { get; }
		public DateTime ModifyTime { get; }
		
		
		public ReceiveSupplyCommandResult(int supplyId, DateTime actualDeliveryDate, DateTime modifyTime)
		{
			this.SupplyId = supplyId;
			this.ActualDeliveryDate = actualDeliveryDate;
			this.ModifyTime = modifyTime;
			
		}
	}
}

