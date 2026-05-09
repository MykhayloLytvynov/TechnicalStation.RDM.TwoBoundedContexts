using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.ModifySku
{
	public class ModifyPartSkuCommand : CommandBase
	{
		public int PartId { get; }
		public string Sku { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyPartSkuCommand(ConnectionInfo connectionInfo, int partId, string sku, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.Sku = sku;
			this.ModifyTime = modifyTime;
			
		}
	}
}

