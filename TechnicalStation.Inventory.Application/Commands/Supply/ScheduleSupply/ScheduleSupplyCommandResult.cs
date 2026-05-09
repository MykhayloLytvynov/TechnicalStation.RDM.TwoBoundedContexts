using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ScheduleSupply
{
	public class ScheduleSupplyCommandResult
	{
		public int SupplyId { get; }
		public DateTime ModifyTime { get; }
		public DateTime ScheduledDeliveryDate { get; }
		
		
		public ScheduleSupplyCommandResult(int supplyId, DateTime modifyTime, DateTime scheduledDeliveryDate)
		{
			this.SupplyId = supplyId;
			this.ModifyTime = modifyTime;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
		}
	}
}

