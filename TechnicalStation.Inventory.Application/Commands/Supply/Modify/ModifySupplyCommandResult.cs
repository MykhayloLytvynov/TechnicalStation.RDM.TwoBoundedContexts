using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Modify
{
	public class ModifySupplyCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int SupplierId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		
		
		public ModifySupplyCommandResult(int id, DateTime modifyTime, int supplierId, DateTime scheduledDeliveryDate)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
		}
	}
}

