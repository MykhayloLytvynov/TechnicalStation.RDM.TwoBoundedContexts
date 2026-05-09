using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.ModifyReorderThreshold
{
	public class ModifyPartReorderThresholdCommand : CommandBase
	{
		public int PartId { get; }
		public int ReorderThreshold { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyPartReorderThresholdCommand(ConnectionInfo connectionInfo, int partId, int reorderThreshold, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.ReorderThreshold = reorderThreshold;
			this.ModifyTime = modifyTime;
			
		}
	}
}

