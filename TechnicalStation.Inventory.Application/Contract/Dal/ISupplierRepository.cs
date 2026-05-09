using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface ISupplierRepository : IRepository<Supplier>
	{
		/// <summary>
		/// Method GetByName returns Supplier.
		/// </summary>
		Task<Supplier> GetByNameAsync(string name);
		
		Task<Supplier> UpdateSupplierAddressAsync(int supplierId, string address);
		Task<Supplier> UpdateSupplierPhoneNumberAsync(int supplierId, string phoneNumber);
		Task<Supplier> UpdateSupplierEmailAsync(int supplierId, string email);
		Task<Supplier> UpdateSupplierWebsiteAsync(int supplierId, string website);
		
		
		
	}
}

