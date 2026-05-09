using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ScheduleSupply
{
	public class ScheduleSupplyCommand : CommandBase
	{
		public int SupplyId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		public DateTime ModifyTime { get; }
		
		
		public ScheduleSupplyCommand(ConnectionInfo connectionInfo, int supplyId, DateTime scheduledDeliveryDate, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			this.ModifyTime = modifyTime;
			
		}
	}
}

