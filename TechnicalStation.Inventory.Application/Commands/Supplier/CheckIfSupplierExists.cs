using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier
{
	public class CheckIfSupplierExistsActivity : ICheckIfExistsActivity<Domain.Supplier.Supplier>
	{
		private ISupplierRepository supplierRepository;
		
		public CheckIfSupplierExistsActivity(ISupplierRepository supplierRepository)
		{
			this.supplierRepository = supplierRepository;
		}
		
		public async Task<Domain.Supplier.Supplier> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.Supplier.Supplier existedEntity = await this.supplierRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"Supplier with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.Supplier.Supplier> Execute(Domain.Supplier.Supplier entity, bool throwIfExists = true)
		{
			Domain.Supplier.Supplier existedEntity = await this.supplierRepository.GetByNameAsync(entity.Name);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Supplier with the Name: {existedEntity.Name} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

