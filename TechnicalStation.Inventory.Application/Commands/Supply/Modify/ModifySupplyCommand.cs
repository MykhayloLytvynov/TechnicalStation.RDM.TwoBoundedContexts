using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Modify
{
	public class ModifySupplyCommand : CommandBase
	{
		public int SupplyId { get; }
		public int SupplierId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifySupplyCommand(ConnectionInfo connectionInfo, int supplyId, int supplierId, DateTime scheduledDeliveryDate, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			this.ModifyTime = modifyTime;
			
		}
	}
}

