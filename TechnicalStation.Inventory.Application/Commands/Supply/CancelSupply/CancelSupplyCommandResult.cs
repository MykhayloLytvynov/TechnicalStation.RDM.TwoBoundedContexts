using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.CancelSupply
{
	public class CancelSupplyCommandResult
	{
		public int SupplyId { get; }
		public DateTime ModifyTime { get; }
		
		
		public CancelSupplyCommandResult(int supplyId, DateTime modifyTime)
		{
			this.SupplyId = supplyId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

