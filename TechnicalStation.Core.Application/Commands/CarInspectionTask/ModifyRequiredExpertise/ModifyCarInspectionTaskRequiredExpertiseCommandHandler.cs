using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ModifyRequiredExpertise
{
	public class ModifyCarInspectionTaskRequiredExpertiseCommandHandler : CarInspectionTaskCommandHandlerBase<ModifyCarInspectionTaskRequiredExpertiseCommand>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		private ICarInspectionTaskRepository carInspectionTaskRepository;
		
		public ModifyCarInspectionTaskRequiredExpertiseCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskRepository = carInspectionTaskRepository;
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task Handle(ModifyCarInspectionTaskRequiredExpertiseCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask existedCarInspectionTask = await repository.GetByIdAsync(carInspectionTaskId);
			
			existedCarInspectionTask.UpdateCarInspectionTaskRequiredExpertise(command.RequiredExpertise, command.TimeStamp, this.carInspectionTaskValidator);
			
			await this.carInspectionTaskRepository.UpdateCarInspectionTaskRequiredExpertiseAsync(command.CarInspectionTaskId, command.RequiredExpertise);
			
			await this.PublishEvents(existedCarInspectionTask.Events);
			
			repository.Free(carInspectionTaskId);
		}
		
	}
}

