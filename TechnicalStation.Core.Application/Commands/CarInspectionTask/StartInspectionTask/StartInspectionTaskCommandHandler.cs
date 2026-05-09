using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask
{
	public class StartInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<StartInspectionTaskCommand>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		private ICarInspectionTaskRepository carInspectionTaskRepository;
		
		public StartInspectionTaskCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskRepository = carInspectionTaskRepository;
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task Handle(StartInspectionTaskCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask existedCarInspectionTask = await repository.GetByIdAsync(carInspectionTaskId);
			
			existedCarInspectionTask.StartInspectionTask(command.ActualStartDateTime, command.TimeStamp, this.carInspectionTaskValidator);
			
			await this.carInspectionTaskRepository.StartInspectionTaskAsync(command.CarInspectionTaskId, command.ActualStartDateTime);
			
			await this.PublishEvents(existedCarInspectionTask.Events);
			
			repository.Free(carInspectionTaskId);
		}
		
	}
}

