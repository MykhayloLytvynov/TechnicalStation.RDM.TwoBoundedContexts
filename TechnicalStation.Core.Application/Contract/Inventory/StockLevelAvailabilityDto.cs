using System;
using Common.Domain;

namespace TechnicalStation.Core.Application.Contract.Inventory
{
	[Serializable]
	public class StockLevelAvailabilityDto
	{
		/// <summary>
		/// Gets or sets the  stock level id
		/// </summary>
		public int StockLevelId { get; set; }
		
		/// <summary>
		/// Gets or sets the  part id
		/// </summary>
		public int PartId { get; set; }
		
		/// <summary>
		/// Gets or sets the  part sku
		/// </summary>
		public string PartSku { get; set; }
		
		/// <summary>
		/// Gets or sets the  part name
		/// </summary>
		public string PartName { get; set; }
		
		/// <summary>
		/// Gets or sets the  batch number
		/// </summary>
		public string BatchNumber { get; set; }
		
		/// <summary>
		/// Gets or sets the  expiry date
		/// </summary>
		public DateTime? ExpiryDate { get; set; }
		
		/// <summary>
		/// Gets or sets the  location name
		/// </summary>
		public string LocationName { get; set; }
		
		/// <summary>
		/// Gets or sets the  available to reserve
		/// </summary>
		public int AvailableToReserve { get; set; }
		
		/// <summary>
		/// Gets or sets the  unit cost
		/// </summary>
		public decimal UnitCost { get; set; }
		
		
		public StockLevelAvailabilityDto(){}
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public StockLevelAvailabilityDto(int stockLevelId, int partId, string partSku, string partName, string batchNumber, DateTime? expiryDate, string locationName, int availableToReserve, decimal unitCost)
		{
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.PartSku = partSku;
			this.PartName = partName;
			this.BatchNumber = batchNumber;
			this.ExpiryDate = expiryDate;
			this.LocationName = locationName;
			this.AvailableToReserve = availableToReserve;
			this.UnitCost = unitCost;
			
			
		}
		
	}
}

