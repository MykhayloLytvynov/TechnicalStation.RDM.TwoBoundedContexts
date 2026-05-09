using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface ISupplyRepository : IRepository<Supply>
	{
		/// <summary>
		/// Method GetBySupplierIdAndScheduledDate returns Supply.
		/// </summary>
		Task<Supply> GetBySupplierIdAndScheduledDateAsync(int supplierId, DateTime scheduledDeliveryDate);
		
		Task<Supply> UpdateSupplyInvoiceNumberAsync(int supplyId, string invoiceNumber);
		
		Task<Supply> ScheduleSupplyAsync(int supplyId , DateTime scheduledDeliveryDate);
		
		Task<Supply> ReceiveSupplyAsync(int supplyId , DateTime? actualDeliveryDate);
		
		Task<Supply> PartiallyReceiveSupplyAsync(int supplyId , DateTime? actualDeliveryDate);
		
		Task<Supply> CancelSupplyAsync(int supplyId );
		
		
		
	}
}

