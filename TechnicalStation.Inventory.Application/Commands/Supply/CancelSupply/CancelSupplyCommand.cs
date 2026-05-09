using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.CancelSupply
{
	public class CancelSupplyCommand : CommandBase
	{
		public int SupplyId { get; }
		public DateTime ModifyTime { get; }
		
		
		public CancelSupplyCommand(ConnectionInfo connectionInfo, int supplyId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

