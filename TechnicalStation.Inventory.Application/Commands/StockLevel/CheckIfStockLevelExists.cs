using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel
{
	public class CheckIfStockLevelExistsActivity : ICheckIfExistsActivity<Domain.StockLevel.StockLevel>
	{
		private IStockLevelRepository stockLevelRepository;
		
		public CheckIfStockLevelExistsActivity(IStockLevelRepository stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
		}
		
		public async Task<Domain.StockLevel.StockLevel> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.StockLevel.StockLevel existedEntity = await this.stockLevelRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"StockLevel with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.StockLevel.StockLevel> Execute(Domain.StockLevel.StockLevel entity, bool throwIfExists = true)
		{
			Domain.StockLevel.StockLevel existedEntity = await this.stockLevelRepository.GetByPartIdAndSupplyItemIdAndLocationIdAsync(entity.PartId, entity.SupplyItemId, entity.LocationId);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"StockLevel with PartId: {existedEntity.PartId}, SupplyItemId: {existedEntity.SupplyItemId}, LocationId: {existedEntity.LocationId} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

