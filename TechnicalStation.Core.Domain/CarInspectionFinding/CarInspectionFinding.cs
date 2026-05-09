// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CarInspectionFinding.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the CarInspectionFinding type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using Common.Domain;
using Common.Domain.Entity;

namespace TechnicalStation.Core.Domain.CarInspectionFinding
{


	/// <summary>
	/// The CarInspectionFinding
	/// </summary>
	public class CarInspectionFinding: EntityBase, Identifiable
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  car inspection task id
		/// </summary>
		public int CarInspectionTaskId { get; set; }
		
		/// <summary>
		/// Gets or sets the  component
		/// </summary>
		public string Component { get; set; }
		
		/// <summary>
		/// Gets or sets the  component condition
		/// </summary>
		public ComponentCondition ComponentCondition { get; set; }
		
		/// <summary>
		/// Gets or sets the  notes
		/// </summary>
		public string Notes { get; set; }
		
		/// <summary>
		/// Gets or sets the  measurements
		/// </summary>
		public string Measurements { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by CarInspectionFindingRepository while fetching the CarInspectionFinding object.
		/// </summary>
		public CarInspectionFinding(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspectionFinding(int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements, ICarInspectionFindingValidator carInspectionFindingValidator)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.Component = component;
			this.ComponentCondition = componentCondition;
			this.Notes = notes;
			this.Measurements = measurements;
			
			carInspectionFindingValidator.Validate(this);
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public CarInspectionFinding(int id, int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements, ICarInspectionFindingValidator carInspectionFindingValidator)
		{
			this.Id = id;
			this.CarInspectionTaskId = carInspectionTaskId;
			this.Component = component;
			this.ComponentCondition = componentCondition;
			this.Notes = notes;
			this.Measurements = measurements;
			
			carInspectionFindingValidator.Validate(this);
			
		}
		
		
		#region Methods
		
		
		#endregion
	}
}

