// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WorkRecommendation.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the WorkRecommendation type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Core.Domain.WorkRecommendation.Rules;


namespace TechnicalStation.Core.Domain.WorkRecommendation
{


	/// <summary>
	/// The WorkRecommendation
	/// </summary>
	public class WorkRecommendation: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  car inspection finding id
		/// </summary>
		public int CarInspectionFindingId { get; set; }
		
		/// <summary>
		/// Gets or sets the  description
		/// </summary>
		public string Description { get; set; }
		
		/// <summary>
		/// Gets or sets the  work recommendation status
		/// </summary>
		public WorkRecommendationStatus WorkRecommendationStatus { get; set; } = WorkRecommendationStatus.Recommended;
		
		/// <summary>
		/// Gets or sets the  work recommendation priority
		/// </summary>
		public WorkRecommendationPriority WorkRecommendationPriority { get; set; }
		
		/// <summary>
		/// Gets or sets the  estimated cost
		/// </summary>
		public decimal EstimatedCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  estimated hours
		/// </summary>
		public decimal EstimatedHours { get; set; }
		
		/// <summary>
		/// Gets or sets the  estimated start date time
		/// </summary>
		public DateTime EstimatedStartDateTime { get; set; }
		
		/// <summary>
		/// Gets or sets the  is safety critical
		/// </summary>
		public bool IsSafetyCritical { get; set; }
		
		/// <summary>
		/// Gets or sets the  approved cost
		/// </summary>
		public decimal? ApprovedCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  customer approval notes
		/// </summary>
		public string? CustomerApprovalNotes { get; set; }
		
		/// <summary>
		/// Gets or sets the  customer reject notes
		/// </summary>
		public string? CustomerRejectNotes { get; set; }
		
		/// <summary>
		/// Gets or sets the  work id
		/// </summary>
		public int? WorkId { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by WorkRecommendationRepository while fetching the WorkRecommendation object.
		/// </summary>
		public WorkRecommendation(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public WorkRecommendation(string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, DateTime estimatedStartDateTime, bool isSafetyCritical, IWorkRecommendationValidator workRecommendationValidator)
		{
			this.CheckRule(new DescriptionCannotBeEmptyRule(description));
			
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.EstimatedStartDateTime = estimatedStartDateTime;
			this.IsSafetyCritical = isSafetyCritical;
			
			workRecommendationValidator.Validate(this);
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public WorkRecommendation(int id, string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, DateTime estimatedStartDateTime, bool isSafetyCritical, IWorkRecommendationValidator workRecommendationValidator)
		{
			this.CheckRule(new DescriptionCannotBeEmptyRule(description));
			
			this.Id = id;
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.EstimatedStartDateTime = estimatedStartDateTime;
			this.IsSafetyCritical = isSafetyCritical;
			
			workRecommendationValidator.Validate(this);
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var workRecommendationAddedEvent = new CreateWorkRecommendationDomainEvent(this.CarInspectionFindingId, this.Description, this.WorkRecommendationPriority, this.EstimatedCost, this.EstimatedHours, this.IsSafetyCritical);
			
			this.AddEvent(workRecommendationAddedEvent);
		}
		
		public void DeleteWorkRecommendation()
		{
		
		
			var workRecommendationDeletedEvent = new DeleteWorkRecommendationDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(workRecommendationDeletedEvent);
		}
		
		public void UpdateWorkRecommendation(string description, WorkRecommendationPriority workRecommendationPriority, decimal estimatedCost, decimal estimatedHours, bool isSafetyCritical, DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Description = description;
			this.WorkRecommendationPriority = workRecommendationPriority;
			this.EstimatedCost = estimatedCost;
			this.EstimatedHours = estimatedHours;
			this.IsSafetyCritical = isSafetyCritical;
			
			
			workRecommendationValidator.Validate(this);
			
			var workRecommendationUpdatedEvent = new UpdateWorkRecommendationDomainEvent(this.Id, this.ModifyTime, this.CarInspectionFindingId, this.Description, this.WorkRecommendationPriority, this.EstimatedCost, this.EstimatedHours, this.IsSafetyCritical);
			this.AddEvent(workRecommendationUpdatedEvent);
		}
		
		
		
		public void UpdateWorkRecommendationCustomerApprovalNotes(string? customerApprovalNotes, DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.CustomerApprovalNotes =  customerApprovalNotes;
			
			workRecommendationValidator.Validate(this);
			
			var workRecommendationCustomerApprovalNotesUpdatedEvent = new UpdateWorkRecommendationCustomerApprovalNotesDomainEvent(this.Id, this.ModifyTime, customerApprovalNotes);
			this.AddEvent(workRecommendationCustomerApprovalNotesUpdatedEvent);
		}
		
		
		public void ApproveWorkRecommendation(decimal? approvedCost, string? customerApprovalNotes,  DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.WorkRecommendationStatus != WorkRecommendationStatus.Recommended)
			{
				throw new Exception($"Can only start inspection from Recommended status");
			}
			
			
			
			this.WorkRecommendationStatus = WorkRecommendationStatus.Approved;
			this.ApprovedCost = approvedCost;
			this.CustomerApprovalNotes = customerApprovalNotes;
			
			
			workRecommendationValidator.Validate(this);
			
			var approveWorkRecommendationDomainEvent = new ApproveWorkRecommendationDomainEvent(this.Id, this.ModifyTime , approvedCost.Value, customerApprovalNotes);
			this.AddEvent(approveWorkRecommendationDomainEvent);
		}
		
		public void RejectWorkRecommendation(string? customerRejectNotes,  DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.WorkRecommendationStatus != WorkRecommendationStatus.Recommended)
			{
				throw new Exception($"Can only start inspection from Recommended status");
			}
			
			
			
			this.WorkRecommendationStatus = WorkRecommendationStatus.Rejected;
			this.CustomerRejectNotes = customerRejectNotes;
			
			
			workRecommendationValidator.Validate(this);
			
			var rejectWorkRecommendationDomainEvent = new RejectWorkRecommendationDomainEvent(this.Id, this.ModifyTime , customerRejectNotes);
			this.AddEvent(rejectWorkRecommendationDomainEvent);
		}
		
		public void ConvertWorkRecommendationToWork(int? workId,  DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.WorkRecommendationStatus != WorkRecommendationStatus.Approved)
			{
				throw new Exception($"Can only finish inspection from Approved status");
			}
			
			
			
			this.WorkRecommendationStatus = WorkRecommendationStatus.ConvertedToWork;
			
			this.WorkId = workId;
			
			
			workRecommendationValidator.Validate(this);
			
			var convertWorkRecommendationToWorkDomainEvent = new ConvertWorkRecommendationToWorkDomainEvent(this.Id, this.ModifyTime , workId.Value);
			this.AddEvent(convertWorkRecommendationToWorkDomainEvent);
		}
		
		public void CompleteWorkOnWorkRecommendation( DateTime versionDateTime, IWorkRecommendationValidator workRecommendationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"WorkRecommendation {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.WorkRecommendationStatus != WorkRecommendationStatus.ConvertedToWork)
			{
				throw new Exception($"Can only finish inspection from ConvertedToWork status");
			}
			
			
			
			this.WorkRecommendationStatus = WorkRecommendationStatus.Completed;
			
			
			workRecommendationValidator.Validate(this);
			
			var completeWorkOnWorkRecommendationDomainEvent = new CompleteWorkOnWorkRecommendationDomainEvent(this.Id, this.ModifyTime , this.WorkId.Value);
			this.AddEvent(completeWorkOnWorkRecommendationDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

