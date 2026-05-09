using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply
{
	public class CheckIfSupplyExistsActivity : ICheckIfExistsActivity<Domain.Supply.Supply>
	{
		private ISupplyRepository supplyRepository;
		
		public CheckIfSupplyExistsActivity(ISupplyRepository supplyRepository)
		{
			this.supplyRepository = supplyRepository;
		}
		
		public async Task<Domain.Supply.Supply> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.Supply.Supply existedEntity = await this.supplyRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"Supply with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.Supply.Supply> Execute(Domain.Supply.Supply entity, bool throwIfExists = true)
		{
			Domain.Supply.Supply existedEntity = await this.supplyRepository.GetBySupplierIdAndScheduledDateAsync(entity.SupplierId, entity.ScheduledDeliveryDate);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Supply with the SupplierId: {existedEntity.SupplierId} and ScheduledDeliveryDate: {existedEntity.ScheduledDeliveryDate} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

