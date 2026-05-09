using System;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Register
{
	public class RegisterInventoryTransactionCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public RegisterInventoryTransactionCommandResult(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

