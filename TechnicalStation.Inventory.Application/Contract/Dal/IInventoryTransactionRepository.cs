using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface IInventoryTransactionRepository : IRepository<InventoryTransaction>
	{
		/// <summary>
		/// Method GetByStockLevelIdAndTypeAndWorkIdAndDate returns InventoryTransaction.
		/// </summary>
		Task<InventoryTransaction> GetByStockLevelIdAndTypeAndWorkIdAndDateAsync(int stockLevelId, InventoryTransactionType transactionType, int? workId, DateTime transactionDate);
		
		/// <summary>
		/// Method GetByWorkId returns List<InventoryTransaction>.
		/// </summary>
		Task<List<InventoryTransaction>> GetByWorkIdAsync(int workId);
		
		/// <summary>
		/// Method GetByStockLevelId returns List<InventoryTransaction>.
		/// </summary>
		Task<List<InventoryTransaction>> GetByStockLevelIdAsync(int stockLevelId);
		
		/// <summary>
		/// Method GetByTransactionType returns List<InventoryTransaction>.
		/// </summary>
		Task<List<InventoryTransaction>> GetByTransactionTypeAsync(InventoryTransactionType transactionType);
		
		/// <summary>
		/// Method GetByStatus returns List<InventoryTransaction>.
		/// </summary>
		Task<List<InventoryTransaction>> GetByStatusAsync(InventoryTransactionStatus status);
		
		/// <summary>
		/// Method GetByDateRange returns List<InventoryTransaction>.
		/// </summary>
		Task<List<InventoryTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
		
		
		
		Task<InventoryTransaction> ReverseInventoryTransactionAsync(int inventoryTransactionId , int reversingTransactionId, string reason, DateTime reversedAt);
		
		Task<InventoryTransaction> MarkAsFailedInventoryTransactionAsync(int inventoryTransactionId , string failureReason);
		
		Task<InventoryTransaction> LinkToWorkInventoryTransactionAsync(int inventoryTransactionId , int workId);
		
		
		
	}
}

