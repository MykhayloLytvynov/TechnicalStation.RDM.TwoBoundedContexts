using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Register
{
	public class RegisterPartCommand : CommandBase
	{
		public string Sku { get; }
		public string Name { get; }
		public string Description { get; }
		public string Manufacturer { get; }
		public string Category { get; }
		public int ReorderThreshold { get; }
		public int OptimalStockLevel { get; }
		public bool IsActive { get; }
		
		
		public RegisterPartCommand(ConnectionInfo connectionInfo, string sku, string name, string description, string manufacturer, string category, int reorderThreshold, int optimalStockLevel, bool isActive)
		: base(connectionInfo)
		{
			this.Sku = sku;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			this.ReorderThreshold = reorderThreshold;
			this.OptimalStockLevel = optimalStockLevel;
			this.IsActive = isActive;
			
		}
	}
}

