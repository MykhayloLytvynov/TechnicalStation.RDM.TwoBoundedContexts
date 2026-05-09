using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding
{
	public class CheckIfCarInspectionFindingExistsActivity : ICheckIfExistsActivity<Domain.CarInspectionFinding.CarInspectionFinding>
	{
		private ICarInspectionFindingRepository carInspectionFindingRepository;
		
		public CheckIfCarInspectionFindingExistsActivity(ICarInspectionFindingRepository carInspectionFindingRepository)
		{
			this.carInspectionFindingRepository = carInspectionFindingRepository;
		}
		
		public async Task<Domain.CarInspectionFinding.CarInspectionFinding> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.CarInspectionFinding.CarInspectionFinding existedEntity = await this.carInspectionFindingRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"CarInspectionFinding with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.CarInspectionFinding.CarInspectionFinding> Execute(Domain.CarInspectionFinding.CarInspectionFinding entity, bool throwIfExists = true)
		{
			Domain.CarInspectionFinding.CarInspectionFinding existedEntity = await this.carInspectionFindingRepository.GetByCarInspectionTaskIdAndComponentAsync(entity.CarInspectionTaskId, entity.Component);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"Car Inspection Finding for the CarInspectionTaskId: {existedEntity.CarInspectionTaskId} Component: {existedEntity.Component} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

