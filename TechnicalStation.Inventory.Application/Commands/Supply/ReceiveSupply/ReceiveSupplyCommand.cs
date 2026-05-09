using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ReceiveSupply
{
	public class ReceiveSupplyCommand : CommandBase
	{
		public int SupplyId { get; }
		public DateTime ActualDeliveryDate { get; }
		public DateTime ModifyTime { get; }
		
		
		public ReceiveSupplyCommand(ConnectionInfo connectionInfo, int supplyId, DateTime actualDeliveryDate, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.ActualDeliveryDate = actualDeliveryDate;
			this.ModifyTime = modifyTime;
			
		}
	}
}

