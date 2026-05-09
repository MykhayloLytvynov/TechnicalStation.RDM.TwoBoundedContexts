using System;
using Common.Domain;

namespace TechnicalStation.Core.Application.Contract.Inventory
{
	[Serializable]
	public class ConsumptionResultDto
	{
		/// <summary>
		/// Gets or sets the  stock level id
		/// </summary>
		public int StockLevelId { get; set; }
		
		/// <summary>
		/// Gets or sets the  consumed quantity
		/// </summary>
		public int ConsumedQuantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  new available quantity
		/// </summary>
		public int NewAvailableQuantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  error message
		/// </summary>
		public string ErrorMessage { get; set; }
		
		/// <summary>
		/// Gets or sets the  unit cost
		/// </summary>
		public decimal UnitCost { get; set; }
		
		/// <summary>
		/// Gets or sets the  success
		/// </summary>
		public bool Success { get; set; }
		
		
		public ConsumptionResultDto(){}
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public ConsumptionResultDto(int stockLevelId, int consumedQuantity, int newAvailableQuantity, string errorMessage, decimal unitCost, bool success)
		{
			this.StockLevelId = stockLevelId;
			this.ConsumedQuantity = consumedQuantity;
			this.NewAvailableQuantity = newAvailableQuantity;
			this.ErrorMessage = errorMessage;
			this.UnitCost = unitCost;
			this.Success = success;
			
			
		}
		
	}
}

