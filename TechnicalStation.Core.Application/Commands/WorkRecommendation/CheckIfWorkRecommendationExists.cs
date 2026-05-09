using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation
{
	public class CheckIfWorkRecommendationExistsActivity : ICheckIfExistsActivity<Domain.WorkRecommendation.WorkRecommendation>
	{
		private IWorkRecommendationRepository workRecommendationRepository;
		
		public CheckIfWorkRecommendationExistsActivity(IWorkRecommendationRepository workRecommendationRepository)
		{
			this.workRecommendationRepository = workRecommendationRepository;
		}
		
		public async Task<Domain.WorkRecommendation.WorkRecommendation> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.WorkRecommendation.WorkRecommendation existedEntity = await this.workRecommendationRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"WorkRecommendation with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.WorkRecommendation.WorkRecommendation> Execute(Domain.WorkRecommendation.WorkRecommendation entity, bool throwIfExists = true)
		{
			Domain.WorkRecommendation.WorkRecommendation existedEntity = await this.workRecommendationRepository.GetByCarInspectionFindingIdAsync(entity.CarInspectionFindingId);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"WorkRecommendation for the CarInspectionFindingId: {existedEntity.CarInspectionFindingId} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

