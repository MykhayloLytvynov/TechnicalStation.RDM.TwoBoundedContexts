using System;
using Common.Domain;

namespace TechnicalStation.Core.Application.Contract.Inventory
{
	[Serializable]
	public class ReserveFromStockLevelRequest
	{
		/// <summary>
		/// Gets or sets the  stock level id
		/// </summary>
		public int StockLevelId { get; set; }
		
		/// <summary>
		/// Gets or sets the  work id
		/// </summary>
		public int WorkId { get; set; }
		
		/// <summary>
		/// Gets or sets the  quantity
		/// </summary>
		public int Quantity { get; set; }
		
		/// <summary>
		/// Gets or sets the  reserved until
		/// </summary>
		public DateTime ReservedUntil { get; set; }
		
		
		public ReserveFromStockLevelRequest(){}
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public ReserveFromStockLevelRequest(int stockLevelId, int workId, int quantity, DateTime reservedUntil)
		{
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ReservedUntil = reservedUntil;
			
			
		}
		
	}
}

