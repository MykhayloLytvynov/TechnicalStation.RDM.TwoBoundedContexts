using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Modify
{
	public class ModifyCarInspectionFindingCommandHandler : CarInspectionTaskCommandHandlerBase<ModifyCarInspectionFindingCommand>
	{
		private ICarInspectionFindingValidator  carInspectionFindingValidator;
		private ICarInspectionFindingRepository carInspectionFindingRepository;
		
		public ModifyCarInspectionFindingCommandHandler(ICarInspectionTaskRepository repository, ICarInspectionFindingRepository carInspectionFindingRepository) : base(repository)
		{
			this.carInspectionFindingRepository = carInspectionFindingRepository;
			this.carInspectionFindingValidator = new CarInspectionFindingValidator(carInspectionFindingRepository, repository);
		}
		
		public async override Task Handle(ModifyCarInspectionFindingCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			int carInspectionFindingId = command.Id;
			
			Domain.CarInspectionTask.CarInspectionTask carInspectionTask = await this.repository.GetByIdAsync(carInspectionTaskId);
			
			Domain.CarInspectionFinding.CarInspectionFinding carInspectionFinding = carInspectionTask.ModifyCarInspectionFinding(command.Id, 
                command.CarInspectionTaskId, command.Component, command.ComponentCondition, command.Notes,
			command.Measurements, command.ModifyTime, carInspectionFindingValidator);
			
			await this.carInspectionFindingRepository.UpdateAsync(carInspectionFinding);
			
			await this.PublishEvents(carInspectionTask.Events);
			
			this.repository.Free(carInspectionTaskId);
		}
	}
}

