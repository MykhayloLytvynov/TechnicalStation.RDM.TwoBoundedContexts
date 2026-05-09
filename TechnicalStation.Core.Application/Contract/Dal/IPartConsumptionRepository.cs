using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface IPartConsumptionRepository : IRepository<PartConsumption>
	{
		/// <summary>
		/// Method GetByWorkIdAndStockLevelIdAndStatus returns PartConsumption.
		/// </summary>
		Task<PartConsumption> GetByWorkIdAndStockLevelIdAndStatusAsync(int workId, int stockLevelId, PartConsumptionStatus status);
		
		/// <summary>
		/// Method GetByWorkId returns List<PartConsumption>.
		/// </summary>
		Task<List<PartConsumption>> GetByWorkIdAsync(int workId);
		
		/// <summary>
		/// Method GetByStockLevelId returns List<PartConsumption>.
		/// </summary>
		Task<List<PartConsumption>> GetByStockLevelIdAsync(int stockLevelId);
		
		/// <summary>
		/// Method GetByPartReservationId returns List<PartConsumption>.
		/// </summary>
		Task<List<PartConsumption>> GetByPartReservationIdAsync(int partReservationId);
		
		/// <summary>
		/// Method GetByStatus returns List<PartConsumption>.
		/// </summary>
		Task<List<PartConsumption>> GetByStatusAsync(PartConsumptionStatus status);
		
		/// <summary>
		/// Method GetByInventoryTransactionId returns PartConsumption.
		/// </summary>
		Task<PartConsumption> GetByInventoryTransactionIdAsync(string inventoryTransactionId);
		
		
		
		Task<PartConsumption> ConfirmPartConsumptionAsync(int partConsumptionId , DateTime confirmedAt, int inventoryTransactionId);
		
		Task<PartConsumption> MarkAsFailedPartConsumptionAsync(int partConsumptionId , string failureReason);
		
		
		
	}
}

