using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ScheduleInspectionTask
{
	public class ScheduleInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<ScheduleInspectionTaskCommand>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		private ICarInspectionTaskRepository carInspectionTaskRepository;
		
		public ScheduleInspectionTaskCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskRepository = carInspectionTaskRepository;
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task Handle(ScheduleInspectionTaskCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask existedCarInspectionTask = await repository.GetByIdAsync(carInspectionTaskId);
			
			existedCarInspectionTask.ScheduleInspectionTask(command.ScheduledDateTime, command.TimeStamp, this.carInspectionTaskValidator);
			
			await this.carInspectionTaskRepository.ScheduleInspectionTaskAsync(command.CarInspectionTaskId, command.ScheduledDateTime);
			
			await this.PublishEvents(existedCarInspectionTask.Events);
			
			repository.Free(carInspectionTaskId);
		}
		
	}
}

