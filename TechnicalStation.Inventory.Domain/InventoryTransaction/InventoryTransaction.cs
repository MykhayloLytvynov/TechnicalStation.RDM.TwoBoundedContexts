// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InventoryTransaction.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the InventoryTransaction type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.InventoryTransaction.Rules;


namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{


	/// <summary>
	/// The InventoryTransaction
	/// </summary>
	public class InventoryTransaction: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  transaction type
		/// </summary>
		public InventoryTransactionType TransactionType { get; set; }
		
		/// <summary>
		/// Gets or sets the  transaction status
		/// </summary>
		public InventoryTransactionStatus TransactionStatus { get; set; } = InventoryTransactionStatus.Completed;
		
		/// <summary>
		/// Gets or sets the  reversed transaction id
		/// </summary>
		public int? ReversedTransactionId { get; set; }
		
		/// <summary>
		/// Gets or sets the  stock level id
		/// </summary>
		public int StockLevelId { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity
		/// </summary>
		public int Quantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  work id
		/// </summary>
		public int? WorkId { get; set; }
		
		/// <summary>
		/// Gets or sets the  transaction date
		/// </summary>
		public DateTime TransactionDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  unit cost
		/// </summary>
		public decimal UnitCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  notes
		/// </summary>
		public string Notes { get; set; }
		
		/// <summary>
		/// Gets or sets the  worker id
		/// </summary>
		public int WorkerId { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by InventoryTransactionRepository while fetching the InventoryTransaction object.
		/// </summary>
		public InventoryTransaction(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public InventoryTransaction(
            InventoryTransactionType transactionType, int? reversedTransactionId, int stockLevelId,
            int quantity, int? workId, DateTime transactionDate, decimal unitCost, string notes,
            int workerId, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			this.CheckRule(new CostMustBeNonNegativeRule(unitCost));
			
			this.TransactionType = transactionType;
			this.ReversedTransactionId = reversedTransactionId;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.WorkId = workId;
			this.TransactionDate = transactionDate;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.WorkerId = workerId;
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public InventoryTransaction(int id, InventoryTransactionType transactionType, int? reversedTransactionId, int stockLevelId, int quantity, int? workId, DateTime transactionDate, decimal unitCost, string notes, int workerId, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			this.CheckRule(new CostMustBeNonNegativeRule(unitCost));
			
			this.Id = id;
			this.TransactionType = transactionType;
			this.ReversedTransactionId = reversedTransactionId;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.WorkId = workId;
			this.TransactionDate = transactionDate;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.WorkerId = workerId;
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var inventoryTransactionAddedEvent = new CreateInventoryTransactionDomainEvent(this.Id, this.ModifyTime, this.TransactionType, this.StockLevelId, this.Quantity, this.WorkId.Value, this.UnitCost, this.WorkerId);
			
			this.AddEvent(inventoryTransactionAddedEvent);
		}
		
		public void DeleteInventoryTransaction()
		{
		
		
			var inventoryTransactionDeletedEvent = new DeleteInventoryTransactionDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(inventoryTransactionDeletedEvent);
		}
		
		public void UpdateInventoryTransaction(string notes, DateTime versionDateTime, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"InventoryTransaction {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Notes = notes;
			
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
			var inventoryTransactionUpdatedEvent = new UpdateInventoryTransactionDomainEvent(this.Id, this.ModifyTime, this.Notes);
			this.AddEvent(inventoryTransactionUpdatedEvent);
		}
		
		
		
		
		
		public void ReverseInventoryTransaction(int reversingTransactionId, string reason, DateTime reversedAt,  DateTime versionDateTime, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"InventoryTransaction {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.TransactionStatus != InventoryTransactionStatus.Completed)
			{
				throw new Exception($"Can only reverse completed transactions");
			}
			
			
			
			this.TransactionStatus = InventoryTransactionStatus.Reversed;
			
			this.ReversedTransactionId = reversingTransactionId;
			
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
			var reverseInventoryTransactionDomainEvent = new ReverseInventoryTransactionDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.Quantity, reversingTransactionId, reason);
			this.AddEvent(reverseInventoryTransactionDomainEvent);
		}
		
		public void MarkAsFailedInventoryTransaction(string failureReason,  DateTime versionDateTime, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"InventoryTransaction {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.TransactionStatus != InventoryTransactionStatus.Completed)
			{
				throw new Exception($"Can only mark completed transactions as failed");
			}
			
			
			
			this.TransactionStatus = InventoryTransactionStatus.Failed;
			
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
			var markAsFailedInventoryTransactionDomainEvent = new MarkAsFailedInventoryTransactionDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.Quantity, failureReason);
			this.AddEvent(markAsFailedInventoryTransactionDomainEvent);
		}
		
		public void LinkToWorkInventoryTransaction(int workId,  DateTime versionDateTime, IInventoryTransactionValidator inventoryTransactionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"InventoryTransaction {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.WorkId.HasValue && this.WorkId.Value == workId)
			{
				throw new Exception($"Cannot link to same work or transaction already linked");
			}
			
			
			
			int? oldWorkId = this.WorkId;
			
			this.WorkId = workId;
			
			
			inventoryTransactionValidator.Validate(this).GetAwaiter().GetResult();
			
			var linkToWorkInventoryTransactionDomainEvent = new LinkToWorkInventoryTransactionDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, oldWorkId.Value, workId);
			this.AddEvent(linkToWorkInventoryTransactionDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

