using System;
using Common.Domain;

namespace TechnicalStation.Core.Application.Contract.Inventory
{
	[Serializable]
	public class ConsumeFromStockLevelRequest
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
		
		
		public ConsumeFromStockLevelRequest(){}
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public ConsumeFromStockLevelRequest(int stockLevelId, int workId, int quantity)
		{
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.Quantity = quantity;
			
			
		}
		
	}
}

