using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.FinishInspectionTask
{
	public class FinishInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<FinishInspectionTaskCommand>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		private ICarInspectionTaskRepository carInspectionTaskRepository;
		
		public FinishInspectionTaskCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskRepository = carInspectionTaskRepository;
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task Handle(FinishInspectionTaskCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask existedCarInspectionTask = await repository.GetByIdAsync(carInspectionTaskId);
			
			existedCarInspectionTask.FinishInspectionTask(command.ActualFinishDateTime, command.TimeStamp, this.carInspectionTaskValidator);
			
			await this.carInspectionTaskRepository.FinishInspectionTaskAsync(command.CarInspectionTaskId, command.ActualFinishDateTime);
			
			await this.PublishEvents(existedCarInspectionTask.Events);
			
			repository.Free(carInspectionTaskId);
		}
		
	}
}

