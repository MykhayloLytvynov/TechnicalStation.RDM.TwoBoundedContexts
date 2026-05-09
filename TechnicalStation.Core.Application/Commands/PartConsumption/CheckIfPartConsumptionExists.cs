using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption
{
	public class CheckIfPartConsumptionExistsActivity : ICheckIfExistsActivity<Domain.PartConsumption.PartConsumption>
	{
		private IPartConsumptionRepository partConsumptionRepository;
		
		public CheckIfPartConsumptionExistsActivity(IPartConsumptionRepository partConsumptionRepository)
		{
			this.partConsumptionRepository = partConsumptionRepository;
		}
		
		public async Task<Domain.PartConsumption.PartConsumption> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.PartConsumption.PartConsumption existedEntity = await this.partConsumptionRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"PartConsumption with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.PartConsumption.PartConsumption> Execute(Domain.PartConsumption.PartConsumption entity, bool throwIfExists = true)
		{
			Domain.PartConsumption.PartConsumption existedEntity = await this.partConsumptionRepository.GetByWorkIdAndStockLevelIdAndStatusAsync(entity.WorkId, entity.StockLevelId, PartConsumptionStatus.Pending);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Pending PartConsumption for WorkId: {existedEntity.WorkId} and StockLevelId: {existedEntity.StockLevelId} already exists.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

