using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Remove
{
	public class RemoveCarInspectionFindingCommandHandler : CarInspectionTaskCommandHandlerBase<RemoveCarInspectionFindingCommand>
	{
		private ICarInspectionFindingRepository carInspectionFindingRepository;
		private ICarInspectionFindingValidator removeCarInspectionFindingValidator;
		
		public RemoveCarInspectionFindingCommandHandler(ICarInspectionTaskRepository repository, ICarInspectionFindingRepository carInspectionFindingRepository ) : base(repository)
		{
			this.carInspectionFindingRepository = carInspectionFindingRepository;
			this.removeCarInspectionFindingValidator = new CarInspectionFindingValidator(this.carInspectionFindingRepository, repository);
		}
		
		public async override Task Handle(RemoveCarInspectionFindingCommand command)
		{
			int carInspectionFindingId = command.CarInspectionFindingId;
			int carInspectionTaskId = command.CarInspectionTaskId;
			
			Domain.CarInspectionTask.CarInspectionTask carInspectionTask = await this.repository.GetByIdAsync(carInspectionTaskId);
			
			carInspectionTask.RemoveCarInspectionFinding(carInspectionFindingId, removeCarInspectionFindingValidator);
			
			await carInspectionFindingRepository.DeleteAsync(carInspectionFindingId);
			
			await this.PublishEvents(carInspectionTask.Events);
			
			this.repository.Free(carInspectionTaskId);
		}
	}
}

