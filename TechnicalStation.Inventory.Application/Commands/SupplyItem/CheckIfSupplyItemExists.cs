using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem
{
	public class CheckIfSupplyItemExistsActivity : ICheckIfExistsActivity<Domain.SupplyItem.SupplyItem>
	{
		private ISupplyItemRepository supplyItemRepository;
		
		public CheckIfSupplyItemExistsActivity(ISupplyItemRepository supplyItemRepository)
		{
			this.supplyItemRepository = supplyItemRepository;
		}
		
		public async Task<Domain.SupplyItem.SupplyItem> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.SupplyItem.SupplyItem existedEntity = await this.supplyItemRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"SupplyItem with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.SupplyItem.SupplyItem> Execute(Domain.SupplyItem.SupplyItem entity, bool throwIfExists = true)
		{
			Domain.SupplyItem.SupplyItem existedEntity = await this.supplyItemRepository.GetBySupplyIdAndPartIdAsync(entity.SupplyId, entity.PartId);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Supply Item for the SupplyId: {existedEntity.SupplyId} PartId: {existedEntity.PartId} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

