// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Part.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Part type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.Part.Rules;


namespace TechnicalStation.Inventory.Domain.Part
{


	/// <summary>
	/// The Part
	/// </summary>
	public class Part: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  sku
		/// </summary>
		public string Sku { get; set; }
		
		/// <summary>
		/// Gets or sets the  name
		/// </summary>
		public string Name { get; set; }
		
		/// <summary>
		/// Gets or sets the  description
		/// </summary>
		public string Description { get; set; }
		
		/// <summary>
		/// Gets or sets the  manufacturer
		/// </summary>
		public string? Manufacturer { get; set; }
		
		/// <summary>
		/// Gets or sets the  category
		/// </summary>
		public string Category { get; set; }
		
		/// <summary>
		/// Gets or sets the  reorder threshold
		/// </summary>
		public int ReorderThreshold { get; set; } = 5;
		
		/// <summary>
		/// Gets or sets the  optimal stock level
		/// </summary>
		public int OptimalStockLevel { get; set; } = 20;
		
		/// <summary>
		/// Gets or sets the  is active
		/// </summary>
		public bool IsActive { get; set; } = true;
		
		
		#endregion
		
		/// <summary>
		/// Used by PartRepository while fetching the Part object.
		/// </summary>
		public Part(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Part(string sku, string name, string description, string? manufacturer, string category, int reorderThreshold, int optimalStockLevel, bool isActive, IPartValidator partValidator)
		{
			this.CheckRule(new SkuCannotBeEmptyRule(sku));
			this.CheckRule(new PartNameCannotBeEmptyRule(name));
			this.CheckRule(new ReorderThresholdMustBePositiveRule(reorderThreshold));
			this.CheckRule(new OptimalStockMustBeGreaterThanReorderRule(optimalStockLevel, reorderThreshold));
			
			this.Sku = sku;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			this.ReorderThreshold = reorderThreshold;
			this.OptimalStockLevel = optimalStockLevel;
			this.IsActive = isActive;
			
			partValidator.Validate(this).GetAwaiter().GetResult(); 
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Part(int id, string sku, string name, string description, string? manufacturer, string category, int reorderThreshold, int optimalStockLevel, bool isActive, IPartValidator partValidator)
		{
			this.CheckRule(new SkuCannotBeEmptyRule(sku));
			this.CheckRule(new PartNameCannotBeEmptyRule(name));
			this.CheckRule(new ReorderThresholdMustBePositiveRule(reorderThreshold));
			this.CheckRule(new OptimalStockMustBeGreaterThanReorderRule(optimalStockLevel, this.ReorderThreshold));
			
			this.Id = id;
			this.Sku = sku;
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			this.ReorderThreshold = reorderThreshold;
			this.OptimalStockLevel = optimalStockLevel;
			this.IsActive = isActive;

            //await 
            partValidator.Validate(this).GetAwaiter().GetResult();
        }
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var partAddedEvent = new CreatePartDomainEvent(this.Id, this.ModifyTime, this.Sku, this.Name, this.Description, this.Manufacturer, this.Category, this.ReorderThreshold, this.OptimalStockLevel, this.IsActive);
			
			this.AddEvent(partAddedEvent);
		}
		
		public void DeletePart()
		{
		
		
			var partDeletedEvent = new DeletePartDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(partDeletedEvent);
		}
		
		public void UpdatePart(string name, string description, string manufacturer, string category, DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.Name = name;
			this.Description = description;
			this.Manufacturer = manufacturer;
			this.Category = category;
			
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var partUpdatedEvent = new UpdatePartDomainEvent(this.Id, this.ModifyTime, this.Name, this.Description, this.Manufacturer, this.Category);
			this.AddEvent(partUpdatedEvent);
		}
		
		
		
		public void UpdatePartSku(string sku, DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Sku =  sku;
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var partSkuUpdatedEvent = new UpdatePartSkuDomainEvent(this.Id, this.ModifyTime, sku);
			this.AddEvent(partSkuUpdatedEvent);
		}
		
		public void UpdatePartReorderThreshold(int reorderThreshold, DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new ReorderThresholdMustBePositiveRule(reorderThreshold));
			
			
			
			this.ReorderThreshold =  reorderThreshold;
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var partReorderThresholdUpdatedEvent = new UpdatePartReorderThresholdDomainEvent(this.Id, this.ModifyTime, reorderThreshold);
			this.AddEvent(partReorderThresholdUpdatedEvent);
		}
		
		public void UpdatePartOptimalStockLevel(int optimalStockLevel, DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new OptimalStockMustBeGreaterThanReorderRule(optimalStockLevel, this.ReorderThreshold));
			
			
			
			this.OptimalStockLevel =  optimalStockLevel;
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var partOptimalStockLevelUpdatedEvent = new UpdatePartOptimalStockLevelDomainEvent(this.Id, this.ModifyTime, optimalStockLevel);
			this.AddEvent(partOptimalStockLevelUpdatedEvent);
		}
		
		
		public void ActivatePart( DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (this.IsActive)
			{
				throw new Exception($"Part is already active");
			}
			
			
			
			this.IsActive = true;
			
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var activatePartDomainEvent = new ActivatePartDomainEvent(this.Id, this.ModifyTime );
			this.AddEvent(activatePartDomainEvent);
		}
		
		public void DeactivatePart( DateTime versionDateTime, IPartValidator partValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Part {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			if (!this.IsActive)
			{
				throw new Exception($"Part is already inactive");
			}
			
			
			
			this.IsActive = false;
			
			
			partValidator.Validate(this).GetAwaiter().GetResult();
			
			var deactivatePartDomainEvent = new DeactivatePartDomainEvent(this.Id, this.ModifyTime );
			this.AddEvent(deactivatePartDomainEvent);
		}
		
		
		
		#endregion
		
	}
}

