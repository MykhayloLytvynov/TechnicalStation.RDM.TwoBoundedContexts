using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify
{
	public class ModifyCarInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<ModifyCarInspectionTaskCommand>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		
		public ModifyCarInspectionTaskCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task Handle(ModifyCarInspectionTaskCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask existedCarInspectionTask = await repository.GetByIdAsync(carInspectionTaskId);
			
			existedCarInspectionTask.UpdateCarInspectionTask(command.CarSystem, command.CarSubSystem, command.ModifyTime, this.carInspectionTaskValidator);
			
			await repository.UpdateAsync(existedCarInspectionTask);
			
			await this.PublishEvents(existedCarInspectionTask.Events);
			
			repository.Free(carInspectionTaskId);
		}
		
	}
}

