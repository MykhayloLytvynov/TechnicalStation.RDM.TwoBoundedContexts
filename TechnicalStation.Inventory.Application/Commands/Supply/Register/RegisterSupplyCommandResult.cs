using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Register
{
	public class RegisterSupplyCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int SupplierId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		
		
		public RegisterSupplyCommandResult(int id, DateTime modifyTime, int supplierId, DateTime scheduledDeliveryDate)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
		}
	}
}

