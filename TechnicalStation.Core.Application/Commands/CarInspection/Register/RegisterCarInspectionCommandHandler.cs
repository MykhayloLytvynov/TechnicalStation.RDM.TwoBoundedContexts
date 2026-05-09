using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspection.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Register
{
	public class RegisterCarInspectionCommandHandler : CarInspectionCommandHandlerBase<RegisterCarInspectionCommand, RegisterCarInspectionCommandResult>
	{
		private ICarInspectionValidator carInspectionValidator;
		
		public RegisterCarInspectionCommandHandler(ICarInspectionRepository carInspectionRepository , IOrderRepository orderRepository) : base(carInspectionRepository)
		{
			this.carInspectionValidator = new CarInspectionValidator(carInspectionRepository , orderRepository);
		}
		
		public override async Task<RegisterCarInspectionCommandResult> Handle(RegisterCarInspectionCommand command)
		{
			Domain.CarInspection.CarInspection carInspection = new Domain.CarInspection.CarInspection(command.OrderId,
			command.IssueDescription,
			command.CustomerConcerns,
			command.CarInspectionType,
			this.carInspectionValidator);
			
			await repository.AddAsync(carInspection);
			
			carInspection.CommitCreation(carInspection.Id);
			
			await this.PublishEvents(carInspection.Events);
			
			Domain.CarInspection.CarInspection existingCarInspection = await repository.GetByIdAsync(carInspection.Id, false);
			
			await this.PublishEvents(carInspection.Events);
			
			return new RegisterCarInspectionCommandResult(existingCarInspection.Id, existingCarInspection.ModifyTime);
		}
		
	}
}

