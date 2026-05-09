using System;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Register
{
	public class RegisterSupplyItemCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public RegisterSupplyItemCommandResult(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

