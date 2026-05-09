// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PartReservation.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the PartReservation type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Core.Domain.PartReservation.Rules;


namespace TechnicalStation.Core.Domain.PartReservation
{


	/// <summary>
	/// The PartReservation
	/// </summary>
	public class PartReservation: EntityBase, Identifiable, IAggregateRoot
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
		/// Gets or sets the  quantity
		/// </summary>
		public int Quantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  status
		/// </summary>
		public PartReservationStatus Status { get; set; } = PartReservationStatus.Active;
		
		/// <summary>
		/// Gets or sets the  reserved at
		/// </summary>
		public DateTime ReservedAt { get; set; }

        /// <summary>
        /// Gets or sets the  reserved until. Should ReservedUntil be updatable (extend reservation)?
        /// </summary>
        public DateTime ReservedUntil { get; set; }
		
		/// <summary>
		/// Gets or sets the  worker id
		/// </summary>
		public int WorkerId { get; set; }
		
		/// <summary>
		/// Gets or sets the  released at
		/// </summary>
		public DateTime? ReleasedAt { get; set; }
		
		/// <summary>
		/// Gets or sets the  consumed at
		/// </summary>
		public DateTime? ConsumedAt { get; set; }
		
		/// <summary>
		/// Gets or sets the  description
		/// </summary>
		public string Description { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by PartReservationRepository while fetching the PartReservation object.
		/// </summary>
		public PartReservation(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public PartReservation(int stockLevelId, 
            int partId, 
            int workId, 
            int quantity, 
            DateTime reservedAt, 
            DateTime reservedUntil, 
            int workerId, 
            string description, 
            IPartReservationValidator partReservationValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ReservedAt = reservedAt;
			this.ReservedUntil = reservedUntil;
			this.WorkerId = workerId;
			this.Description = description;
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public PartReservation(int id, int stockLevelId, int partId, int workId, int quantity, DateTime reservedAt, DateTime reservedUntil, int workerId, string description, IPartReservationValidator partReservationValidator)
		{
			this.CheckRule(new QuantityMustBePositiveRule(quantity));
			
			this.Id = id;
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ReservedAt = reservedAt;
			this.ReservedUntil = reservedUntil;
			this.WorkerId = workerId;
			this.Description = description;
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var partReservationAddedEvent = new CreatePartReservationDomainEvent(this.Id, this.ModifyTime, this.StockLevelId, this.WorkId, this.PartId, this.Quantity, this.WorkerId);
			
			this.AddEvent(partReservationAddedEvent);
		}
		
		public void DeletePartReservation()
		{
		
		
			var partReservationDeletedEvent = new DeletePartReservationDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(partReservationDeletedEvent);
		}
		
		public void UpdatePartReservation(string description, DateTime versionDateTime, IPartReservationValidator partReservationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartReservation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Description = description;
			
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
			var partReservationUpdatedEvent = new UpdatePartReservationDomainEvent(this.Description);
			this.AddEvent(partReservationUpdatedEvent);
		}
		
		public void AssignToWorkPartReservation(int workId,  DateTime versionDateTime, IPartReservationValidator partReservationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartReservation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartReservationStatus.Active)
			{
				throw new Exception($"Can only assign active reservations");
			}
			
			
			
			
			int oldWorkId = this.WorkId;
			
			this.WorkId = workId;
			
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
			var assignToWorkPartReservationDomainEvent = new AssignToWorkPartReservationDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, oldWorkId, this.WorkId, this.WorkerId);
			this.AddEvent(assignToWorkPartReservationDomainEvent);
		}
		
		public void ConsumePartReservation(int consumedQuantity, DateTime consumedAt,  DateTime versionDateTime, IPartReservationValidator partReservationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartReservation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartReservationStatus.Active || this.Quantity < consumedQuantity)
			{
				throw new Exception($"Cannot consume more than reserved or inactive reservation");
			}
			
			
			
			
			this.Quantity -= consumedQuantity;
			
			this.ConsumedAt = consumedAt;
			
			if (this.Quantity == 0) this.Status = PartReservationStatus.Consumed;
			
			
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
			var consumePartReservationDomainEvent = new ConsumePartReservationDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.WorkId, consumedQuantity, consumedAt);
			this.AddEvent(consumePartReservationDomainEvent);
		}
		
		public void ReleasePartReservation(int releasedQuantity, DateTime releasedAt,  DateTime versionDateTime, IPartReservationValidator partReservationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartReservation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartReservationStatus.Active || this.Quantity < releasedQuantity)
			{
				throw new Exception($"Cannot release more than reserved or inactive reservation");
			}
			
			
			
			
			this.Quantity -= releasedQuantity;
			
			this.ReleasedAt = releasedAt;
			
			if (this.Quantity == 0) this.Status = PartReservationStatus.Released;
			
			
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
			var releasePartReservationDomainEvent = new ReleasePartReservationDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.WorkId, releasedQuantity, releasedAt);
			this.AddEvent(releasePartReservationDomainEvent);
		}
		
		public void MarkAsExpiredPartReservation( DateTime versionDateTime, IPartReservationValidator partReservationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"PartReservation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.Status != PartReservationStatus.Active || DateTime.UtcNow <= this.ReservedUntil)
			{
				throw new Exception($"Cannot expire inactive reservation or reservation not yet expired");
			}
			
			
			
			this.Status = PartReservationStatus.Expired;
			
			
			partReservationValidator.Validate(this).GetAwaiter().GetResult();
			
			var markAsExpiredPartReservationDomainEvent = new MarkAsExpiredPartReservationDomainEvent(this.Id, this.ModifyTime , this.StockLevelId, this.WorkId);
			this.AddEvent(markAsExpiredPartReservationDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

