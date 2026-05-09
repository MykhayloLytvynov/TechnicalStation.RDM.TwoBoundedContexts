using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.SupplyItem
{
	public class CreateSupplyItemDomainEvent : DomainEventBase
	{
		public int SupplyId { get; }
		public int PartId { get; }
		public int Quantity { get; }
		public decimal UnitCost { get; }
		public decimal SellingPrice { get; }
		public string BatchNumber { get; }
		public DateTime ManufactureDate { get; }
		public DateTime ExpiryDate { get; }
		
		
		public CreateSupplyItemDomainEvent(int supplyId, int partId, int quantity, decimal unitCost, decimal sellingPrice, string batchNumber, DateTime manufactureDate, DateTime expiryDate)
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

