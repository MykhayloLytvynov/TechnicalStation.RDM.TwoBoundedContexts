// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Location.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Location type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.Location.Rules;


namespace TechnicalStation.Inventory.Domain.Location
{


	/// <summary>
	/// The Location
	/// </summary>
	public class Location: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  code
		/// </summary>
		public string Code { get; set; }
		
		/// <summary>
		/// Gets or sets the  name
		/// </summary>
		public string Name { get; set; }
		
		/// <summary>
		/// Gets or sets the  description
		/// </summary>
		public string Description { get; set; }
		
		/// <summary>
		/// Gets or sets the  location type
		/// </summary>
		public LocationType LocationType { get; set; }
		
		/// <summary>
		/// Gets or sets the  address
		/// </summary>
		public string? Address { get; set; }
		
		/// <summary>
		/// Gets or sets the  is active
		/// </summary>
		public bool IsActive { get; set; } = true;
		
		
		#endregion
		
		/// <summary>
		/// Used by LocationRepository while fetching the Location object.
		/// </summary>
		public Location(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Location(string code, string name, string description, LocationType locationType, string? address, bool isActive, ILocationValidator locationValidator)
		{
			this.CheckRule(new CodeCannotBeEmptyRule(code));
			this.CheckRule(new NameCannotBeEmptyRule(name));
			
			this.Code = code;
			this.Name = name;
			this.Description = description;
			this.LocationType = locationType;
			this.Address = address;
			this.IsActive = isActive;
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Location(int id, string code, string name, string description, LocationType locationType, string? address, bool isActive, ILocationValidator locationValidator)
		{
			this.CheckRule(new CodeCannotBeEmptyRule(code));
			this.CheckRule(new NameCannotBeEmptyRule(name));
			
			this.Id = id;
			this.Code = code;
			this.Name = name;
			this.Description = description;
			this.LocationType = locationType;
			this.Address = address;
			this.IsActive = isActive;
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var locationAddedEvent = new CreateLocationDomainEvent(this.Id, this.ModifyTime, this.Code, this.Name, this.Description, this.LocationType, this.Address, this.IsActive);
			
			this.AddEvent(locationAddedEvent);
		}
		
		public void DeleteLocation()
		{
		
		
			var locationDeletedEvent = new DeleteLocationDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(locationDeletedEvent);
		}
		
		public void UpdateLocation(string name, string description, string address, DateTime versionDateTime, ILocationValidator locationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Location {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Name = name;
			this.Description = description;
			this.Address = address;
			
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
			var locationUpdatedEvent = new UpdateLocationDomainEvent(this.Id, this.ModifyTime, this.Name, this.Description, this.Address);
			this.AddEvent(locationUpdatedEvent);
		}
		
		
		
		public void UpdateLocationCode(string code, DateTime versionDateTime, ILocationValidator locationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Location {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Code =  code;
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
			var locationCodeUpdatedEvent = new UpdateLocationCodeDomainEvent(this.Id, this.ModifyTime, code);
			this.AddEvent(locationCodeUpdatedEvent);
		}
		
		
		public void ActivateLocation( DateTime versionDateTime, ILocationValidator locationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Location {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.IsActive)
			{
				throw new Exception($"Location is already active");
			}
			
			
			
			this.IsActive = true;
			
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
			var activateLocationDomainEvent = new ActivateLocationDomainEvent(this.Id, this.ModifyTime );
			this.AddEvent(activateLocationDomainEvent);
		}
		
		public void DeactivateLocation( DateTime versionDateTime, ILocationValidator locationValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Location {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (!this.IsActive)
			{
				throw new Exception($"Location is already inactive");
			}
			
			
			
			this.IsActive = false;
			
			
			locationValidator.Validate(this).GetAwaiter().GetResult();
			
			var deactivateLocationDomainEvent = new DeactivateLocationDomainEvent(this.Id, this.ModifyTime );
			this.AddEvent(deactivateLocationDomainEvent);
		}
		
		
		
		
		#endregion
		
	}
}

