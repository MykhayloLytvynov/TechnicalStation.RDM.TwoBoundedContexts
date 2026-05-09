// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CarInspection.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the CarInspection type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Core.Domain.CarInspection.Rules;

namespace TechnicalStation.Core.Domain.CarInspection
{


	/// <summary>
	/// The CarInspection
	/// </summary>
	public class CarInspection: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  order id
		/// </summary>
		public int OrderId { get; set; }
		
		/// <summary>
		/// Gets or sets the  issue description
		/// </summary>
		public string IssueDescription { get; set; }
		
		/// <summary>
		/// Gets or sets the  customer concerns
		/// </summary>
		public string CustomerConcerns { get; set; }
		
		/// <summary>
		/// Gets or sets the  car inspection type
		/// </summary>
		public CarInspectionType CarInspectionType { get; set; }
		
		/// <summary>
		/// Gets or sets the  car inspection status
		/// </summary>
		public CarInspectionStatus CarInspectionStatus { get; set; } = CarInspectionStatus.Requested;
		
		/// <summary>
		/// Gets or sets the  scheduled date
		/// </summary>
		public DateTime? ScheduledDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  actual start date
		/// </summary>
		public DateTime? ActualStartDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  actual complete date
		/// </summary>
		public DateTime? ActualCompleteDate { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by CarInspectionRepository while fetching the CarInspection object.
		/// </summary>
		public CarInspection(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspection(int orderId, string issueDescription, string customerConcerns, CarInspectionType carInspectionType, ICarInspectionValidator carInspectionValidator)
		{
			this.CheckRule(new IssueDescriptionCannotBeEmptyRule(issueDescription));
			
			this.OrderId = orderId;
			this.IssueDescription = issueDescription;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
			carInspectionValidator.Validate(this);
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspection(int id, int orderId, string issueDescription, string customerConcerns, CarInspectionType carInspectionType, ICarInspectionValidator carInspectionValidator)
		{
			this.CheckRule(new IssueDescriptionCannotBeEmptyRule(issueDescription));
			
			this.Id = id;
			this.OrderId = orderId;
			this.IssueDescription = issueDescription;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
			carInspectionValidator.Validate(this);
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var carInspectionAddedEvent = new CreateCarInspectionDomainEvent(this.Id, this.ModifyTime, this.OrderId, this.IssueDescription, this.CustomerConcerns);
			
			this.AddEvent(carInspectionAddedEvent);
		}
		
		public void DeleteCarInspection()
		{
		
		
			var carInspectionDeletedEvent = new DeleteCarInspectionDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(carInspectionDeletedEvent);
		}
		
		public void UpdateCarInspection(string customerConcerns, CarInspectionType carInspectionType, DateTime versionDateTime, ICarInspectionValidator carInspectionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspection {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
			
			carInspectionValidator.Validate(this);
			
			var carInspectionUpdatedEvent = new UpdateCarInspectionDomainEvent(this.Id, this.ModifyTime, this.CustomerConcerns, this.CarInspectionType);
			this.AddEvent(carInspectionUpdatedEvent);
		}
		
		
		
		public void UpdateCarInspectionIssueDescription(string issueDescription, DateTime versionDateTime, ICarInspectionValidator carInspectionValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspection {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new IssueDescriptionCannotBeEmptyRule(issueDescription));
			
			
			
			this.IssueDescription =  issueDescription;
			
			carInspectionValidator.Validate(this);
			
			var carInspectionIssueDescriptionUpdatedEvent = new UpdateCarInspectionIssueDescriptionDomainEvent(this.Id, this.ModifyTime, issueDescription);
			this.AddEvent(carInspectionIssueDescriptionUpdatedEvent);
		}
		
		
		
		
		#endregion
		
	}
}

