using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation
{
	public class CheckIfPartReservationExistsActivity : ICheckIfExistsActivity<Domain.PartReservation.PartReservation>
	{
		private IPartReservationRepository partReservationRepository;
		
		public CheckIfPartReservationExistsActivity(IPartReservationRepository partReservationRepository)
		{
			this.partReservationRepository = partReservationRepository;
		}
		
		public async Task<Domain.PartReservation.PartReservation> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.PartReservation.PartReservation existedEntity = await this.partReservationRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"PartReservation with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.PartReservation.PartReservation> Execute(Domain.PartReservation.PartReservation entity, bool throwIfExists = true)
		{
			Domain.PartReservation.PartReservation existedEntity = await this.partReservationRepository.GetByWorkIdAndStockLevelIdAsync(entity.WorkId, entity.StockLevelId);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"PartReservation for WorkId: {existedEntity.WorkId} and StockLevelId: {existedEntity.StockLevelId} already exists.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

