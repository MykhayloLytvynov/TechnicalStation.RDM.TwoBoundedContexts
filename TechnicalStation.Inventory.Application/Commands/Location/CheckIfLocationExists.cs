using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location
{
	public class CheckIfLocationExistsActivity : ICheckIfExistsActivity<Domain.Location.Location>
	{
		private ILocationRepository locationRepository;
		
		public CheckIfLocationExistsActivity(ILocationRepository locationRepository)
		{
			this.locationRepository = locationRepository;
		}
		
		public async Task<Domain.Location.Location> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.Location.Location existedEntity = await this.locationRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"Location with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.Location.Location> Execute(Domain.Location.Location entity, bool throwIfExists = true)
		{
			Domain.Location.Location existedEntity = await this.locationRepository.GetByCodeAsync(entity.Code);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Location with the Code: {existedEntity.Code} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

