// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StockLevel.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the StockLevel type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.StockLevel.Rules;


namespace TechnicalStation.Inventory.Domain.StockLevel
{


	/// <summary>
	/// The StockLevel
	/// </summary>
	public class StockLevel: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  part id
		/// </summary>
		public int PartId { get; set; }
		
		/// <summary>
		/// Gets or sets the  supply item id
		/// </summary>
		public int SupplyItemId { get; set; }
		
		/// <summary>
		/// Gets or sets the  location id
		/// </summary>
		public int LocationId { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity available
		/// </summary>
		public int QuantityAvailable { get; set; } = 0;
		
		/// <summary>
		/// Gets or sets the  quantity reserved
		/// </summary>
		public int QuantityReserved { get; set; } = 0;
		
		
		#endregion
		
		/// <summary>
		/// Used by StockLevelRepository while fetching the StockLevel object.
		/// </summary>
		public StockLevel(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public StockLevel(int partId, int supplyItemId, int locationId, int quantityAvailable, int quantityReserved, IStockLevelValidator stockLevelValidator)
		{
			this.CheckRule(new AvailableCannotBeNegativeRule(quantityAvailable));
			this.CheckRule(new ReservedCannotExceedAvailableRule(quantityReserved, quantityAvailable));
			
			this.PartId = partId;
			this.SupplyItemId = supplyItemId;
			this.LocationId = locationId;
			this.QuantityAvailable = quantityAvailable;
			this.QuantityReserved = quantityReserved;
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public StockLevel(int id, int partId, int supplyItemId, int locationId, int quantityAvailable, int quantityReserved, IStockLevelValidator stockLevelValidator)
		{
			this.CheckRule(new AvailableCannotBeNegativeRule(quantityAvailable));
			this.CheckRule(new ReservedCannotExceedAvailableRule(quantityReserved, quantityAvailable));
			
			this.Id = id;
			this.PartId = partId;
			this.SupplyItemId = supplyItemId;
			this.LocationId = locationId;
			this.QuantityAvailable = quantityAvailable;
			this.QuantityReserved = quantityReserved;
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var stockLevelAddedEvent = new CreateStockLevelDomainEvent(this.PartId, this.SupplyItemId, this.LocationId, this.QuantityAvailable);
			
			this.AddEvent(stockLevelAddedEvent);
		}
		
		public void DeleteStockLevel()
		{
		
		
			var stockLevelDeletedEvent = new DeleteStockLevelDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(stockLevelDeletedEvent);
		}
		
		public void UpdateStockLevel(int locationId, DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.LocationId = locationId;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var stockLevelUpdatedEvent = new UpdateStockLevelDomainEvent(this.Id, this.ModifyTime, this.LocationId);
			this.AddEvent(stockLevelUpdatedEvent);
		}
		
		
		
		/// <summary>
		/// Method GetAvailableQuantity returns int.
		/// </summary>
		public int GetAvailableQuantity()
		{
		return this.QuantityAvailable - this.QuantityReserved;
		}
		
		/// <summary>
		/// Method IsBelowThreshold returns bool.
		/// </summary>
		public bool IsBelowThreshold(int threshold)
		{
		return this.GetAvailableQuantity() <= threshold;
		}
		
		
		
		public void IncreaseStock(int quantity,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity < 0)
			{
				throw new Exception($"Quantity must be positive");
			}
			
			
			
			this.QuantityAvailable += quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var increaseStockDomainEvent = new IncreaseStockDomainEvent(this.Id, this.ModifyTime , quantity, this.QuantityAvailable);
			this.AddEvent(increaseStockDomainEvent);
		}
		
		public void DecreaseStock(int quantity,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity == 0 ||  this.QuantityAvailable - this.QuantityReserved <= quantity)
			{
				throw new Exception($"Insufficient available stock");
			}
			
			
			
			this.QuantityAvailable -= quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var decreaseStockDomainEvent = new DecreaseStockDomainEvent(this.Id, this.ModifyTime , quantity, this.QuantityAvailable);
			this.AddEvent(decreaseStockDomainEvent);
		}
		
		public void ReserveStock(int quantity,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity == 0 || this.QuantityAvailable - this.QuantityReserved <= quantity)
			{
				throw new Exception($"Insufficient available stock for reservation");
			}
			
			
			
			this.QuantityReserved += quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var reserveStockDomainEvent = new ReserveStockDomainEvent(this.Id, this.ModifyTime , quantity, this.QuantityReserved);
			this.AddEvent(reserveStockDomainEvent);
		}
		
		public void ReleaseReservation(int quantity,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity == 0 || this.QuantityReserved <= quantity)
			{
				throw new Exception($"Cannot release more than reserved");
			}
			
			
			
			this.QuantityReserved -= quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var releaseReservationDomainEvent = new ReleaseReservationDomainEvent(this.Id, this.ModifyTime , quantity, this.QuantityReserved);
			this.AddEvent(releaseReservationDomainEvent);
		}
		
		public void ConsumeReserved(int quantity,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity == 0 || this.QuantityReserved <= quantity)
			{
				throw new Exception($"Cannot consume more than reserved");
			}
			
			
			
			this.QuantityReserved -= quantity;
			this.QuantityAvailable -= quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var consumeReservedDomainEvent = new ConsumeReservedDomainEvent(this.Id, this.ModifyTime , quantity, this.QuantityAvailable, this.QuantityReserved);
			this.AddEvent(consumeReservedDomainEvent);
		}
		
		public void TransferStock(int quantity, int targetLocationId,  DateTime versionDateTime, IStockLevelValidator stockLevelValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"StockLevel {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (quantity == 0 || this.QuantityAvailable - this.QuantityReserved <= quantity)
			{
				throw new Exception($"Insufficient available stock for transfer");
			}
			
			
			
			this.QuantityAvailable -= quantity;
			
			
			stockLevelValidator.Validate(this).GetAwaiter().GetResult();
			
			var transferStockDomainEvent = new TransferStockDomainEvent(this.Id, this.ModifyTime , quantity, targetLocationId, this.QuantityAvailable);
			this.AddEvent(transferStockDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

