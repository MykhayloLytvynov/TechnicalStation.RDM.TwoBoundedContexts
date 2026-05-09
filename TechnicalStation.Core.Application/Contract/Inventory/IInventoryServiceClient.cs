using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace TechnicalStation.Core.Application.Contract.Inventory
{
	public interface IInventoryServiceClient
	{
		/// <summary>
		/// Method GetAvailableStockLevels returns List<StockLevelAvailabilityDto>.
		/// </summary>
		Task<List<StockLevelAvailabilityDto>> GetAvailableStockLevelsAsync(int partId);
		
		/// <summary>
		/// Method ReserveFromStockLevel returns ReservationResultDto.
		/// </summary>
		Task<ReservationResultDto> ReserveFromStockLevelAsync(ReserveFromStockLevelRequest request);
		
		/// <summary>
		/// Method ConsumeFromStockLevel returns ConsumptionResultDto.
		/// </summary>
		Task<ConsumptionResultDto> ConsumeFromStockLevelAsync(ConsumeFromStockLevelRequest request);
		
		
	}
}

