using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface ISupplyItemRepository : IRepository<SupplyItem>
	{
		/// <summary>
		/// Method GetCollectionBySupplyId returns List<SupplyItem>.
		/// </summary>
		Task<List<SupplyItem>> GetCollectionBySupplyIdAsync(int supplyId);
		
		/// <summary>
		/// Method GetBySupplyIdAndPartId returns SupplyItem.
		/// </summary>
		Task<SupplyItem> GetBySupplyIdAndPartIdAsync(int supplyId, int partId);
		
		
		
		
	}
}

