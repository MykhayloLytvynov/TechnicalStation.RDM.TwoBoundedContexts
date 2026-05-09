// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SupplyItem.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the SupplyItem type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.SupplyItem.Rules;

namespace TechnicalStation.Inventory.Domain.SupplyItem
{


	/// <summary>
	/// The SupplyItem
	/// </summary>
	public class SupplyItem: EntityBase, Identifiable
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  supply id
		/// </summary>
		public int SupplyId { get; set; }
		
		/// <summary>
		/// Gets or sets the  part id
		/// </summary>
		public int PartId { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity
		/// </summary>
		public int Quantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  unit cost
		/// </summary>
		public decimal UnitCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  selling price
		/// </summary>
		public decimal SellingPrice { get; set; }
		
		/// <summary>
		/// Gets or sets the  batch number
		/// </summary>
		public string BatchNumber { get; set; }
		
		/// <summary>
		/// Gets or sets the  manufacture date
		/// </summary>
		public DateTime ManufactureDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  expiry date
		/// </summary>
		public DateTime ExpiryDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity received
		/// </summary>
		public int? QuantityReceived { get; set; } = 0;
		
		
		#endregion
		
		/// <summary>
		/// Used by SupplyItemRepository while fetching the SupplyItem object.
		/// </summary>
		public SupplyItem(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public SupplyItem(int supplyId, int partId, int quantity, decimal unitCost, decimal sellingPrice, string batchNumber, DateTime manufactureDate, DateTime expiryDate, ISupplyItemValidator supplyItemValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			this.CheckRule(new UnitCostMustBePositiveRule(unitCost));
			this.CheckRule(new ExpiryAfterManufactureRule(expiryDate, manufactureDate));
			
			this.SupplyId = supplyId;
			this.PartId = partId;
			this.Quantity = quantity;
			this.UnitCost = unitCost;
			this.SellingPrice = sellingPrice;
			this.BatchNumber = batchNumber;
			this.ManufactureDate = manufactureDate;
			this.ExpiryDate = expiryDate;
			
			supplyItemValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public SupplyItem(int id, int supplyId, int partId, int quantity, decimal unitCost, decimal sellingPrice, string batchNumber, DateTime manufactureDate, DateTime expiryDate, ISupplyItemValidator supplyItemValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			this.CheckRule(new UnitCostMustBePositiveRule(unitCost));
			this.CheckRule(new ExpiryAfterManufactureRule(expiryDate, manufactureDate));
			
			this.Id = id;
			this.SupplyId = supplyId;
			this.PartId = partId;
			this.Quantity = quantity;
			this.UnitCost = unitCost;
			this.SellingPrice = sellingPrice;
			this.BatchNumber = batchNumber;
			this.ManufactureDate = manufactureDate;
			this.ExpiryDate = expiryDate;
			
			supplyItemValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void ReceiveSupplyItemQuantity(int quantity,  DateTime versionDateTime, ISupplyItemValidator supplyItemValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"SupplyItem {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity <= this.Quantity - this.QuantityReceived && quantity > 0)
			{
				throw new Exception($"Cannot receive more than ordered quantity");
			}
			
			
			
			this.QuantityReceived += quantity;
			
			
			supplyItemValidator.Validate(this).GetAwaiter().GetResult();
			
			var receiveSupplyItemQuantityDomainEvent = new ReceiveSupplyItemQuantityDomainEvent(this.Id, this.ModifyTime , quantity);
			this.AddEvent(receiveSupplyItemQuantityDomainEvent);
		}
		
		
		
		#endregion
	}
}

