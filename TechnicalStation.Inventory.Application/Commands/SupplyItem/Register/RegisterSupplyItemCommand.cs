using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Register
{
	public class RegisterSupplyItemCommand : CommandBase
	{
		public int SupplyId { get; }
		public int PartId { get; }
		public int Quantity { get; }
		public decimal UnitCost { get; }
		public decimal SellingPrice { get; }
		public string BatchNumber { get; }
		public DateTime ManufactureDate { get; }
		public DateTime ExpiryDate { get; }
		
		
		public RegisterSupplyItemCommand(ConnectionInfo connectionInfo, int supplyId, int partId, int quantity, decimal unitCost, decimal sellingPrice, string batchNumber, DateTime manufactureDate, DateTime expiryDate)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.PartId = partId;
			this.Quantity = quantity;
			this.UnitCost = unitCost;
			this.SellingPrice = sellingPrice;
			this.BatchNumber = batchNumber;
			this.ManufactureDate = manufactureDate;
			this.ExpiryDate = expiryDate;
			
		}
	}
}

