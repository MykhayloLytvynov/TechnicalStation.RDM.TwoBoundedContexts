// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Supply.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Supply type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.Supply.Rules;
using TechnicalStation.Inventory.Domain.SupplyItem;


namespace TechnicalStation.Inventory.Domain.Supply
{


	/// <summary>
	/// The Supply
	/// </summary>
	public class Supply: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  supplier id
		/// </summary>
		public int SupplierId { get; set; }
		
		/// <summary>
		/// Gets or sets the  scheduled delivery date
		/// </summary>
		public DateTime ScheduledDeliveryDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  actual delivery date
		/// </summary>
		public DateTime? ActualDeliveryDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  invoice number
		/// </summary>
		public string? InvoiceNumber { get; set; }
		
		/// <summary>
		/// Gets or sets the  status
		/// </summary>
		public SupplyStatus Status { get; set; } = SupplyStatus.Requested;
		
		/// <summary>
		/// Gets or sets the  supply item collection
		/// </summary>
		public List<SupplyItem.SupplyItem> SupplyItemCollection { get; set; } = new List<SupplyItem.SupplyItem>();
		
		
		#endregion
		
		/// <summary>
		/// Used by SupplyRepository while fetching the Supply object.
		/// </summary>
		public Supply(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Supply(int supplierId, DateTime scheduledDeliveryDate, string? invoiceNumber, ISupplyValidator supplyValidator)
		{
			this.CheckRule(new ScheduledDateCannotBePastRule(scheduledDeliveryDate));
			this.CheckRule(new InvoiceNumberCannotBeEmptyRule(invoiceNumber));
			
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			this.InvoiceNumber = invoiceNumber;
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Supply(int id, int supplierId, DateTime scheduledDeliveryDate, string? invoiceNumber, ISupplyValidator supplyValidator)
		{
			this.CheckRule(new ScheduledDateCannotBePastRule(scheduledDeliveryDate));
			this.CheckRule(new InvoiceNumberCannotBeEmptyRule(invoiceNumber));
			
			this.Id = id;
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			this.InvoiceNumber = invoiceNumber;
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var supplyAddedEvent = new CreateSupplyDomainEvent(this.Id, this.ModifyTime, this.SupplierId, this.ScheduledDeliveryDate);
			
			this.AddEvent(supplyAddedEvent);
		}
		
		public void DeleteSupply()
		{
			if (this.SupplyItemCollection.Count > 0)
			{
				throw new Exception($"Supply cannot be unregistered, because he has {SupplyItemCollection.Count} registered supplyItems. Unregister them first and try to run the operation again.");
			}
			
			
			var supplyDeletedEvent = new DeleteSupplyDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(supplyDeletedEvent);
		}
		
		public void UpdateSupply(int supplierId, DateTime scheduledDeliveryDate, DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplyUpdatedEvent = new UpdateSupplyDomainEvent(this.Id, this.ModifyTime, this.SupplierId, this.ScheduledDeliveryDate);
			this.AddEvent(supplyUpdatedEvent);
		}
		
		public void AddSupplyItem(SupplyItem.SupplyItem supplyItem)
		{
			this.SupplyItemCollection.Add(supplyItem);
			var domainEvent = new CreateSupplyItemDomainEvent(supplyItem.SupplyId, supplyItem.PartId, supplyItem.Quantity, supplyItem.UnitCost, supplyItem.SellingPrice, supplyItem.BatchNumber, supplyItem.ManufactureDate, supplyItem.ExpiryDate);
			this.AddEvent(domainEvent);
		}
		
		public void RemoveSupplyItem(int supplyItemId, ISupplyItemValidator validator)
		{
			SupplyItem.SupplyItem supplyItem = this.GetSupplyItem(supplyItemId);
			validator.Validate(supplyItem);
			
			this.SupplyItemCollection.Remove(supplyItem);
			
			var domainEvent = new DeleteSupplyItemDomainEvent(supplyItem.Id, supplyItem.ModifyTime);
			this.AddEvent(domainEvent);
		}
		
		public SupplyItem.SupplyItem GetSupplyItem(int supplyItemId)
		{
			foreach (var supplyItem in SupplyItemCollection)
			{
				if (supplyItem.Id == supplyItemId)
				{
					return supplyItem;
				}
			}
			
			throw new Exception($"SupplyId: {this.Id} does not own SupplyItem: {supplyItemId}.");
		}
		
		protected void UpdateSupplyItem(SupplyItem.SupplyItem supplyItem)
		{
			int index = this.SupplyItemCollection.FindIndex(c => c.Id == supplyItem.Id);
			
			if (index >= 0)
			{
				this.SupplyItemCollection[index] = supplyItem;
			}
			else
			{
				throw new Exception($"SupplyId: {this.Id} does not own SupplyItem: {supplyItem.Id}.");
			}
		}
		
		public SupplyItem.SupplyItem ModifySupplyItem(int supplyItemId, int supplyId, int partId, int quantity, decimal unitCost, decimal sellingPrice, string batchNumber, DateTime manufactureDate, DateTime expiryDate, DateTime versionDateTime, ISupplyItemValidator supplyItemValidator)
		{
			SupplyItem.SupplyItem oldSupplyItem = this.GetSupplyItem(supplyItemId);
			
			if (oldSupplyItem.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			SupplyItem.SupplyItem supplyItem = new SupplyItem.SupplyItem(supplyItemId, supplyId, partId, quantity, unitCost, sellingPrice, batchNumber, manufactureDate, expiryDate, supplyItemValidator);
			
			this.UpdateSupplyItem(supplyItem);
			
			var domainEvent = new UpdateSupplyItemDomainEvent(supplyItem.SupplyId, supplyItem.PartId, supplyItem.Quantity, supplyItem.UnitCost, supplyItem.SellingPrice, supplyItem.BatchNumber, supplyItem.ManufactureDate, supplyItem.ExpiryDate);
			
			this.AddEvent(domainEvent);
			
			return supplyItem;
		}
		
		
		public void UpdateSupplyInvoiceNumber(string? invoiceNumber, DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new InvoiceNumberCannotBeEmptyRule(invoiceNumber));
			
			
			
			this.InvoiceNumber =  invoiceNumber;
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplyInvoiceNumberUpdatedEvent = new UpdateSupplyInvoiceNumberDomainEvent(this.Id, this.ModifyTime, invoiceNumber);
			this.AddEvent(supplyInvoiceNumberUpdatedEvent);
		}
		
		
		public void ScheduleSupply(DateTime scheduledDeliveryDate,  DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status == SupplyStatus.Requested)
			{
				throw new Exception($"Can only schedule requested supplies");
			}
			
			
			
			this.Status = SupplyStatus.Scheduled;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var scheduleSupplyDomainEvent = new ScheduleSupplyDomainEvent(this.Id, this.ModifyTime , scheduledDeliveryDate);
			this.AddEvent(scheduleSupplyDomainEvent);
		}
		
		public void ReceiveSupply(DateTime? actualDeliveryDate,  DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status == SupplyStatus.Scheduled || this.Status == SupplyStatus.PartiallyReceived)
			{
				throw new Exception($"Can only receive scheduled or partially received supplies");
			}
			
			
			
			this.Status = SupplyStatus.Received;
			this.ActualDeliveryDate = actualDeliveryDate;
			
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var receiveSupplyDomainEvent = new ReceiveSupplyDomainEvent(this.Id, this.ModifyTime , actualDeliveryDate.Value);
			this.AddEvent(receiveSupplyDomainEvent);
		}
		
		public void PartiallyReceiveSupply(DateTime? actualDeliveryDate,  DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status == SupplyStatus.Scheduled)
			{
				throw new Exception($"Can only partially receive scheduled supplies");
			}
			
			
			
			this.Status = SupplyStatus.PartiallyReceived;
			this.ActualDeliveryDate = actualDeliveryDate;
			
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var partiallyReceiveSupplyDomainEvent = new PartiallyReceiveSupplyDomainEvent(this.Id, this.ModifyTime , actualDeliveryDate.Value);
			this.AddEvent(partiallyReceiveSupplyDomainEvent);
		}
		
		public void CancelSupply( DateTime versionDateTime, ISupplyValidator supplyValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supply {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != SupplyStatus.Received && this.Status != SupplyStatus.Cancelled)
			{
				throw new Exception($"Cannot cancel received or already cancelled supplies");
			}
			
			
			
			this.Status = SupplyStatus.Cancelled;
			
			
			supplyValidator.Validate(this).GetAwaiter().GetResult();
			
			var cancelSupplyDomainEvent = new CancelSupplyDomainEvent(this.Id, this.ModifyTime );
			this.AddEvent(cancelSupplyDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

