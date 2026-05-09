using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Modify
{
	public class ModifyPartCommand : CommandBase
	{
		public int PartId { get; }
		public string Name { get; }
		public string Description { get; }
		public string Manufacturer { get; }
		public string Category { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyPartCommand(ConnectionInfo connectionInfo, int partId, string name, string description, string manufacturer, string category, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			this.ModifyTime = modifyTime;
			
		}
	}
}

