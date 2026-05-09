using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface IPartRepository : IRepository<Part>
	{
		/// <summary>
		/// Method GetBySku returns Part.
		/// </summary>
		Task<Part> GetBySkuAsync(string sku);
		
		Task<Part> UpdatePartSkuAsync(int partId, string sku);
		Task<Part> UpdatePartReorderThresholdAsync(int partId, int reorderThreshold);
		Task<Part> UpdatePartOptimalStockLevelAsync(int partId, int optimalStockLevel);
		
		Task<Part> ActivatePartAsync(int partId );
		
		Task<Part> DeactivatePartAsync(int partId );
		
		
		
	}
}

