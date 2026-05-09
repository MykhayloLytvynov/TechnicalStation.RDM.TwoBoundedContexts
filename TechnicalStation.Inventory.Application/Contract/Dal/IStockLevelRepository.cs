using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface IStockLevelRepository : IRepository<StockLevel>
	{
		/// <summary>
		/// Method GetByPartIdAndSupplyItemIdAndLocationId returns StockLevel.
		/// </summary>
		Task<StockLevel> GetByPartIdAndSupplyItemIdAndLocationIdAsync(int partId, int supplyItemId, int locationId);
		
		/// <summary>
		/// Method GetAvailableStockByPartIdAndLocation returns List<StockLevel>.
		/// </summary>
		Task<List<StockLevel>> GetAvailableStockByPartIdAndLocationAsync(int partId, int locationId);
		
		/// <summary>
		/// Method GetReservedStockByPartIdAndLocation returns List<StockLevel>.
		/// </summary>
		Task<List<StockLevel>> GetReservedStockByPartIdAndLocationAsync(int partId, int locationId);
		
		/// <summary>
		/// Method GetStockBelowThreshold returns List<StockLevel>.
		/// </summary>
		Task<List<StockLevel>> GetStockBelowThresholdAsync(int partId, int locationId, int threshold);
		
		
		
		Task<StockLevel> IncreaseStockAsync(int stockLevelId , int quantity);
		
		Task<StockLevel> DecreaseStockAsync(int stockLevelId , int quantity);
		
		Task<StockLevel> ReserveStockAsync(int stockLevelId , int quantity);
		
		Task<StockLevel> ReleaseReservationAsync(int stockLevelId , int quantity);
		
		Task<StockLevel> ConsumeReservedAsync(int stockLevelId , int quantity);
		
		Task<StockLevel> TransferStockAsync(int stockLevelId , int quantity, int targetLocationId);
		
		
		
	}
}

