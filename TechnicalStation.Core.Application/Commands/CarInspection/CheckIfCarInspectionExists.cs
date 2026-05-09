using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection
{
	public class CheckIfCarInspectionExistsActivity : ICheckIfExistsActivity<Domain.CarInspection.CarInspection>
	{
		private ICarInspectionRepository carInspectionRepository;
		
		public CheckIfCarInspectionExistsActivity(ICarInspectionRepository carInspectionRepository)
		{
			this.carInspectionRepository = carInspectionRepository;
		}
		
		public async Task<Domain.CarInspection.CarInspection> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.CarInspection.CarInspection existedEntity = await this.carInspectionRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"CarInspection with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.CarInspection.CarInspection> Execute(Domain.CarInspection.CarInspection entity, bool throwIfExists = true)
		{
			Domain.CarInspection.CarInspection existedEntity = await this.carInspectionRepository.GetByOrderIdAndIssueDescriptionAsync(entity.OrderId, entity.IssueDescription);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"CarInspection with the Name: {existedEntity.OrderId} {existedEntity.IssueDescription} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

