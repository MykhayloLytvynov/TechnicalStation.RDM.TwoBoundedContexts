// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CarInspectionTask.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the CarInspectionTask type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Core.Domain.CarInspectionTask.Rules;
using TechnicalStation.Core.Domain.CarInspectionFinding;


namespace TechnicalStation.Core.Domain.CarInspectionTask
{


	/// <summary>
	/// The CarInspectionTask
	/// </summary>
	public class CarInspectionTask: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  car inspection id
		/// </summary>
		public int CarInspectionId { get; set; }
		
		/// <summary>
		/// Gets or sets the  worker id
		/// </summary>
		public int WorkerId { get; set; }
		
		/// <summary>
		/// Gets or sets the  car system
		/// </summary>
		public string CarSystem { get; set; }
		
		/// <summary>
		/// Gets or sets the  car sub system
		/// </summary>
		public string CarSubSystem { get; set; }
		
		/// <summary>
		/// Gets or sets the  car inspection task status
		/// </summary>
		public CarInspectionTaskStatus CarInspectionTaskStatus { get; set; } = CarInspectionTaskStatus.Requested;
		
		/// <summary>
		/// Gets or sets the  scheduled date time
		/// </summary>
		public DateTime? ScheduledDateTime { get; set; }
		
		/// <summary>
		/// Gets or sets the  actual start date time
		/// </summary>
		public DateTime? ActualStartDateTime { get; set; }
		
		/// <summary>
		/// Gets or sets the  actual finish date time
		/// </summary>
		public DateTime? ActualFinishDateTime { get; set; }
		
		/// <summary>
		/// Gets or sets the  required expertise
		/// </summary>
		public string RequiredExpertise { get; set; }
		
		/// <summary>
		/// Gets or sets the  car inspection finding collection
		/// </summary>
		public List<CarInspectionFinding.CarInspectionFinding> CarInspectionFindingCollection { get; set; } = new List<CarInspectionFinding.CarInspectionFinding>();
		
		
		#endregion
		
		/// <summary>
		/// Used by CarInspectionTaskRepository while fetching the CarInspectionTask object.
		/// </summary>
		public CarInspectionTask(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspectionTask(int workerId, string carSystem, string carSubSystem, string requiredExpertise, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			this.CheckRule(new RequiredExpertiseCannotBeEmptyRule(requiredExpertise));
			
			this.WorkerId = workerId;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			this.RequiredExpertise = requiredExpertise;
			
			carInspectionTaskValidator.Validate(this);
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspectionTask(int id, int workerId, string carSystem, string carSubSystem, string requiredExpertise, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			this.CheckRule(new RequiredExpertiseCannotBeEmptyRule(requiredExpertise));
			
			this.Id = id;
			this.WorkerId = workerId;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			this.RequiredExpertise = requiredExpertise;
			
			carInspectionTaskValidator.Validate(this);
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var carInspectionTaskAddedEvent = new CreateCarInspectionTaskDomainEvent(this.Id, this.ModifyTime, this.CarInspectionId, this.WorkerId, this.CarSystem, this.CarSubSystem, this.RequiredExpertise);
			
			this.AddEvent(carInspectionTaskAddedEvent);
		}
		
		public void DeleteCarInspectionTask()
		{
			if (this.CarInspectionFindingCollection.Count > 0)
			{
				throw new Exception($"CarInspectionTask cannot be unregistered, because he has {CarInspectionFindingCollection.Count} registered carInspectionFindings. Unregister them first and try to run the operation again.");
			}
			
			
			var carInspectionTaskDeletedEvent = new DeleteCarInspectionTaskDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(carInspectionTaskDeletedEvent);
		}
		
		public void UpdateCarInspectionTask(string carSystem, string carSubSystem, DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			
			
			carInspectionTaskValidator.Validate(this);
			
			var carInspectionTaskUpdatedEvent = new UpdateCarInspectionTaskDomainEvent(this.Id, this.ModifyTime, this.CarSystem, this.CarSubSystem);
			this.AddEvent(carInspectionTaskUpdatedEvent);
		}
		
		public void AddCarInspectionFinding(CarInspectionFinding.CarInspectionFinding carInspectionFinding)
		{
			this.CarInspectionFindingCollection.Add(carInspectionFinding);
			var domainEvent = new CreateCarInspectionFindingDomainEvent(carInspectionFinding.CarInspectionTaskId, carInspectionFinding.Component, carInspectionFinding.ComponentCondition, carInspectionFinding.Notes, carInspectionFinding.Measurements);
			this.AddEvent(domainEvent);
		}
		
		public void RemoveCarInspectionFinding(int carInspectionFindingId, ICarInspectionFindingValidator validator)
		{
			CarInspectionFinding.CarInspectionFinding carInspectionFinding = this.GetCarInspectionFinding(carInspectionFindingId);
			validator.Validate(carInspectionFinding);
			
			this.CarInspectionFindingCollection.Remove(carInspectionFinding);
			
			var domainEvent = new DeleteCarInspectionFindingDomainEvent(carInspectionFinding.Id, carInspectionFinding.ModifyTime);
			this.AddEvent(domainEvent);
		}
		
		public CarInspectionFinding.CarInspectionFinding GetCarInspectionFinding(int carInspectionFindingId)
		{
			foreach (var carInspectionFinding in CarInspectionFindingCollection)
			{
				if (carInspectionFinding.Id == carInspectionFindingId)
				{
					return carInspectionFinding;
				}
			}
			
			throw new Exception($"CarInspectionTaskId: {this.Id} does not own CarInspectionFinding: {carInspectionFindingId}.");
		}
		
		protected void UpdateCarInspectionFinding(CarInspectionFinding.CarInspectionFinding carInspectionFinding)
		{
			int index = this.CarInspectionFindingCollection.FindIndex(c => c.Id == carInspectionFinding.Id);
			
			if (index >= 0)
			{
				this.CarInspectionFindingCollection[index] = carInspectionFinding;
			}
			else
			{
				throw new Exception($"CarInspectionTaskId: {this.Id} does not own CarInspectionFinding: {carInspectionFinding.Id}.");
			}
		}
		
		public CarInspectionFinding.CarInspectionFinding ModifyCarInspectionFinding(int carInspectionFindingId, int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements, DateTime versionDateTime, ICarInspectionFindingValidator carInspectionFindingValidator)
		{
			CarInspectionFinding.CarInspectionFinding oldCarInspectionFinding = this.GetCarInspectionFinding(carInspectionFindingId);
			
			if (oldCarInspectionFinding.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			CarInspectionFinding.CarInspectionFinding carInspectionFinding = new CarInspectionFinding.CarInspectionFinding(carInspectionFindingId, carInspectionTaskId, component, componentCondition, notes, measurements, carInspectionFindingValidator);
			
			this.UpdateCarInspectionFinding(carInspectionFinding);
			
			var domainEvent = new UpdateCarInspectionFindingDomainEvent(carInspectionFinding.CarInspectionTaskId, carInspectionFinding.Component, carInspectionFinding.ComponentCondition, carInspectionFinding.Notes, carInspectionFinding.Measurements);
			
			this.AddEvent(domainEvent);
			
			return carInspectionFinding;
		}
		
		
		public void UpdateCarInspectionTaskWorkerId(int workerId, DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.WorkerId =  workerId;
			
			carInspectionTaskValidator.Validate(this);
			
			var carInspectionTaskWorkerIdUpdatedEvent = new UpdateCarInspectionTaskWorkerIdDomainEvent(this.Id, this.ModifyTime, workerId);
			this.AddEvent(carInspectionTaskWorkerIdUpdatedEvent);
		}
		
		public void UpdateCarInspectionTaskRequiredExpertise(string requiredExpertise, DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.RequiredExpertise =  requiredExpertise;
			
			carInspectionTaskValidator.Validate(this);
			
			var carInspectionTaskRequiredExpertiseUpdatedEvent = new UpdateCarInspectionTaskRequiredExpertiseDomainEvent(this.Id, this.ModifyTime, requiredExpertise);
			this.AddEvent(carInspectionTaskRequiredExpertiseUpdatedEvent);
		}
		
		
		public void ScheduleInspectionTask(DateTime? scheduledDateTime,  DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.CarInspectionTaskStatus != CarInspectionTaskStatus.Requested &&
			this.CarInspectionTaskStatus != CarInspectionTaskStatus.Scheduled)
			{
				throw new Exception($"Can only start inspection from Requested or Scheduled status");
			}
			
			
			
			this.CarInspectionTaskStatus = CarInspectionTaskStatus.Scheduled;
			this.ScheduledDateTime = scheduledDateTime;
			
			
			carInspectionTaskValidator.Validate(this);
			
			var scheduleInspectionTaskDomainEvent = new ScheduleInspectionTaskDomainEvent(this.Id, this.ModifyTime , scheduledDateTime.Value);
			this.AddEvent(scheduleInspectionTaskDomainEvent);
		}
		
		public void StartInspectionTask(DateTime? actualStartDateTime,  DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.CarInspectionTaskStatus != CarInspectionTaskStatus.Scheduled)
			{
				throw new Exception($"Can only start inspection from Scheduled status");
			}
			
			
			
			this.CarInspectionTaskStatus = CarInspectionTaskStatus.InProgress;
			this.ActualStartDateTime = actualStartDateTime;
			
			
			carInspectionTaskValidator.Validate(this);
			
			var startInspectionTaskDomainEvent = new StartInspectionTaskDomainEvent(this.Id, this.ModifyTime , actualStartDateTime.Value);
			this.AddEvent(startInspectionTaskDomainEvent);
		}
		
		public void FinishInspectionTask(DateTime? actualFinishDateTime,  DateTime versionDateTime, ICarInspectionTaskValidator carInspectionTaskValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"CarInspectionTask {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.CarInspectionTaskStatus != CarInspectionTaskStatus.InProgress && this.ActualStartDateTime > actualFinishDateTime)
			{
				throw new Exception($"Can only finish inspection from InProgress status and actual finish datetime cannot be less than actual start datetime");
			}
			
			
			
			this.CarInspectionTaskStatus = CarInspectionTaskStatus.Done;
			
			this.ActualFinishDateTime = actualFinishDateTime;
			
			
			carInspectionTaskValidator.Validate(this);
			
			var finishInspectionTaskDomainEvent = new FinishInspectionTaskDomainEvent(this.Id, this.ModifyTime , actualFinishDateTime.Value);
			this.AddEvent(finishInspectionTaskDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

