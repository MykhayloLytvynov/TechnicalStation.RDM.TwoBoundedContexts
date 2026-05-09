using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask
{
	public class CheckIfCarInspectionTaskExistsActivity : ICheckIfExistsActivity<Domain.CarInspectionTask.CarInspectionTask>
	{
		private ICarInspectionTaskRepository carInspectionTaskRepository;
		
		public CheckIfCarInspectionTaskExistsActivity(ICarInspectionTaskRepository carInspectionTaskRepository)
		{
			this.carInspectionTaskRepository = carInspectionTaskRepository;
		}
		
		public async Task<Domain.CarInspectionTask.CarInspectionTask> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.CarInspectionTask.CarInspectionTask existedEntity = await this.carInspectionTaskRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"CarInspectionTask with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.CarInspectionTask.CarInspectionTask> Execute(Domain.CarInspectionTask.CarInspectionTask entity, bool throwIfExists = true)
		{
			Domain.CarInspectionTask.CarInspectionTask existedEntity = await this.carInspectionTaskRepository.GetByCarInspectionIdAndSystemAndSubSystemAsync(entity.CarInspectionId, entity.CarSystem, entity.CarSubSystem);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"CarInspectionTask with the CarInspectionId: {existedEntity.CarInspectionId} CarSystem: {existedEntity.CarSystem} CarSubSystem: {existedEntity.CarSubSystem} already exists. [Id] = {existedEntity.Id}";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

