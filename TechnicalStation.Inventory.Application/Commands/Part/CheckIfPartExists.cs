using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part
{
	public class CheckIfPartExistsActivity : ICheckIfExistsActivity<Domain.Part.Part>
	{
		private IPartRepository partRepository;
		
		public CheckIfPartExistsActivity(IPartRepository partRepository)
		{
			this.partRepository = partRepository;
		}
		
		public async Task<Domain.Part.Part> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.Part.Part existedEntity = await this.partRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"Part with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.Part.Part> Execute(Domain.Part.Part entity, bool throwIfExists = true)
		{
			Domain.Part.Part existedEntity = await this.partRepository.GetBySkuAsync(entity.Sku);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Part with the SKU: {existedEntity.Sku} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

