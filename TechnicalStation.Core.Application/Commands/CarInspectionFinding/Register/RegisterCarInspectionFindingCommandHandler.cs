using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Base;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Register
{
	public class RegisterCarInspectionFindingCommandHandler : CarInspectionTaskCommandHandlerBase<RegisterCarInspectionFindingCommand, RegisterCarInspectionFindingCommandResult>
	{
		private ICarInspectionFindingValidator  carInspectionFindingValidator;
		private ICarInspectionFindingRepository carInspectionFindingRepository;
		
		public RegisterCarInspectionFindingCommandHandler(ICarInspectionTaskRepository repository, ICarInspectionFindingRepository carInspectionFindingRepository) : base(repository)
		{
			this.carInspectionFindingRepository = carInspectionFindingRepository;
			this.carInspectionFindingValidator = new CarInspectionFindingValidator(carInspectionFindingRepository, repository);
		}
		
		public async override Task<RegisterCarInspectionFindingCommandResult> Handle(RegisterCarInspectionFindingCommand command)
		{
			int carInspectionTaskId = command.CarInspectionTaskId;
			Domain.CarInspectionTask.CarInspectionTask carInspectionTask = await this.repository.GetByIdAsync(carInspectionTaskId, true);
			
			Domain.CarInspectionFinding.CarInspectionFinding carInspectionFinding = new Domain.CarInspectionFinding.CarInspectionFinding(command.CarInspectionTaskId, command.Component, command.ComponentCondition, command.Notes, command.Measurements, carInspectionFindingValidator);
			
			await this.carInspectionFindingRepository.AddAsync(carInspectionFinding);
			
			carInspectionFinding = await this.carInspectionFindingRepository.GetByIdAsync(carInspectionFinding.Id);
			
			carInspectionTask.AddCarInspectionFinding(carInspectionFinding);
			
			await this.PublishEvents(carInspectionTask.Events);
			
			this.repository.Free(carInspectionTaskId);
			
			return new RegisterCarInspectionFindingCommandResult(carInspectionFinding.Id, carInspectionFinding.ModifyTime);
		}
	}
}

