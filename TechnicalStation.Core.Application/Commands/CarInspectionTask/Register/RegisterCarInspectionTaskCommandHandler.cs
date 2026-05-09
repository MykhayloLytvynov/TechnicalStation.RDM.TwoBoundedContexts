using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Register
{
	public class RegisterCarInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<RegisterCarInspectionTaskCommand, RegisterCarInspectionTaskCommandResult>
	{
		private ICarInspectionTaskValidator carInspectionTaskValidator;
		
		public RegisterCarInspectionTaskCommandHandler(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository) : base(carInspectionTaskRepository)
		{
			this.carInspectionTaskValidator = new CarInspectionTaskValidator(carInspectionTaskRepository , carInspectionRepository, workerRepository);
		}
		
		public override async Task<RegisterCarInspectionTaskCommandResult> Handle(RegisterCarInspectionTaskCommand command)
		{
			Domain.CarInspectionTask.CarInspectionTask carInspectionTask = new Domain.CarInspectionTask.CarInspectionTask(command.CarInspectionId,
			command.WorkerId,
			command.CarSystem,
			command.CarSubSystem,
			command.RequiredExpertise,
			this.carInspectionTaskValidator);
			
			await repository.AddAsync(carInspectionTask);
			
			carInspectionTask.CommitCreation(carInspectionTask.Id);
			
			await this.PublishEvents(carInspectionTask.Events);
			
			Domain.CarInspectionTask.CarInspectionTask existingCarInspectionTask = await repository.GetByIdAsync(carInspectionTask.Id, false);
			
			await this.PublishEvents(carInspectionTask.Events);
			
			return new RegisterCarInspectionTaskCommandResult(existingCarInspectionTask.Id,
			existingCarInspectionTask.ModifyTime,
			existingCarInspectionTask.CarInspectionId,
			existingCarInspectionTask.WorkerId,
			existingCarInspectionTask.CarSystem,
			existingCarInspectionTask.CarSubSystem,
			existingCarInspectionTask.RequiredExpertise);
		}
		
	}
}

