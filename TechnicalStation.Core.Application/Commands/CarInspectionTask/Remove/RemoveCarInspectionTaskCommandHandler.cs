using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Remove
{
	public class RemoveCarInspectionTaskCommandHandler : CarInspectionTaskCommandHandlerBase<RemoveCarInspectionTaskCommand>
	{
	
		public RemoveCarInspectionTaskCommandHandler(ICarInspectionTaskRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveCarInspectionTaskCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask carInspectionTaskToRemove = await this.checkIfExists.Execute(carInspectionTaskId);
			carInspectionTaskToRemove.DeleteCarInspectionTask();
			
			await repository.DeleteAsync(carInspectionTaskId);
			
			await this.PublishEvents(carInspectionTaskToRemove.Events);
		}
	}
}

