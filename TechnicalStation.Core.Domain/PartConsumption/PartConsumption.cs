// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PartConsumption.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the PartConsumption type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Core.Domain.PartConsumption.Rules;


namespace TechnicalStation.Core.Domain.PartConsumption
{


	/// <summary>
	/// The PartConsumption
	/// </summary>
	public class PartConsumption: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  stock level id
		/// </summary>
		public int StockLevelId { get; set; }
		
		/// <summary>
		/// Gets or sets the  part id
		/// </summary>
		public int PartId { get; set; }
		
		/// <summary>
		/// Gets or sets the  work id
		/// </summary>
		public int WorkId { get; set; }
		
		/// <summary>
		/// Gets or sets the  part reservation id
		/// </summary>
		public int PartReservationId { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity
		/// </summary>
		public int Quantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  status
		/// </summary>
		public PartConsumptionStatus Status { get; set; } = PartConsumptionStatus.Pending;
		
		/// <summary>
		/// Gets or sets the  worker id
		/// </summary>
		public int WorkerId { get; set; }
		
		/// <summary>
		/// Gets or sets the  consumed at
		/// </summary>
		public DateTime ConsumedAt { get; set; }
		
		/// <summary>
		/// Gets or sets the  confirmed at
		/// </summary>
		public DateTime? ConfirmedAt { get; set; }
		
		/// <summary>
		/// Gets or sets the  unit cost
		/// </summary>
		public decimal UnitCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  notes
		/// </summary>
		public string Notes { get; set; }
		
		/// <summary>
		/// Gets or sets the  inventory transaction id
		/// </summary>
		public int InventoryTransactionId { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by PartConsumptionRepository while fetching the PartConsumption object.
		/// </summary>
		public PartConsumption(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public PartConsumption(int stockLevelId, int partId, int workId, int partReservationId, int quantity, int workerId, DateTime consumedAt, decimal unitCost, string notes, int inventoryTransactionId, IPartConsumptionValidator partConsumptionValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.PartReservationId = partReservationId;
			this.Quantity = quantity;
			this.WorkerId = workerId;
			this.ConsumedAt = consumedAt;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.InventoryTransactionId = inventoryTransactionId;
			
			partConsumptionValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public PartConsumption(int id, int stockLevelId, int partId, int workId, int partReservationId, int quantity, int workerId, DateTime consumedAt, decimal unitCost, string notes, int inventoryTransactionId, IPartConsumptionValidator partConsumptionValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			
			this.Id = id;
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.PartReservationId = partReservationId;
			this.Quantity = quantity;
			this.WorkerId = workerId;
			this.ConsumedAt = consumedAt;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.InventoryTransactionId = inventoryTransactionId;
			
			partConsumptionValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var partConsumptionAddedEvent = new CreatePartConsumptionDomainEvent(this.Id, this.ModifyTime, this.StockLevelId, this.WorkId, this.PartId, this.Quantity, this.UnitCost, this.WorkerId, this.InventoryTransactionId);
			
			this.AddEvent(partConsumptionAddedEvent);
		}
		
		public void DeletePartConsumption()
		{
		
		
			var partConsumptionDeletedEvent = new DeletePartConsumptionDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(partConsumptionDeletedEvent);
		}
		
		public void UpdatePartConsumption(string notes, DateTime versionDateTime, IPartConsumptionValidator partConsumptionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartConsumption {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Notes = notes;
			
			
			partConsumptionValidator.Validate(this).GetAwaiter().GetResult();
			
			var partConsumptionUpdatedEvent = new UpdatePartConsumptionDomainEvent(this.Notes);
			this.AddEvent(partConsumptionUpdatedEvent);
		}
		
		
		
		
		
		public void ConfirmPartConsumption(DateTime confirmedAt, int inventoryTransactionId,  DateTime versionDateTime, IPartConsumptionValidator partConsumptionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartConsumption {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartConsumptionStatus.Pending)
			{
				throw new Exception($"Can only confirm pending consumptions");
			}
			
			
			
			
			this.Status = PartConsumptionStatus.Confirmed;
			
			this.ConfirmedAt = confirmedAt;
			
			this.InventoryTransactionId = inventoryTransactionId;
			
			
			partConsumptionValidator.Validate(this).GetAwaiter().GetResult();
			
			var confirmPartConsumptionDomainEvent = new ConfirmPartConsumptionDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.WorkId, this.Quantity, confirmedAt, inventoryTransactionId);
			this.AddEvent(confirmPartConsumptionDomainEvent);
		}
		
		public void MarkAsFailedPartConsumption(string failureReason,  DateTime versionDateTime, IPartConsumptionValidator partConsumptionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartConsumption {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartConsumptionStatus.Pending)
			{
				throw new Exception($"Can only mark pending consumptions as failed");
			}
			
			
			
			
			this.Status = PartConsumptionStatus.Failed;
			
			this.Notes += failureReason;
			
			
			partConsumptionValidator.Validate(this).GetAwaiter().GetResult();
			
			var markAsFailedPartConsumptionDomainEvent = new MarkAsFailedPartConsumptionDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.WorkId, this.Quantity, failureReason);
			this.AddEvent(markAsFailedPartConsumptionDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

