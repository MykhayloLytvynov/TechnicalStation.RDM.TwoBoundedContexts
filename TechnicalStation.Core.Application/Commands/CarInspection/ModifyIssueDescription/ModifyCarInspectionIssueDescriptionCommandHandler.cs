using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspection;
using TechnicalStation.Core.Application.Commands.CarInspection.Base;
using TechnicalStation.Core.Application.Commands.CarInspection.Modify;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.ModifyIssueDescription
{
	public class ModifyCarInspectionIssueDescriptionCommandHandler : CarInspectionCommandHandlerBase<ModifyCarInspectionIssueDescriptionCommand>
	{
		private ICarInspectionValidator carInspectionValidator;
		
		public ModifyCarInspectionIssueDescriptionCommandHandler(ICarInspectionRepository carInspectionRepository , IOrderRepository orderRepository) : base(carInspectionRepository)
		{
			this.carInspectionValidator = new CarInspectionValidator(carInspectionRepository , orderRepository);
		}
		
		public override async Task Handle(ModifyCarInspectionIssueDescriptionCommand command)
		{
			int carInspectionId = command.CarInspectionId;
			
			Domain.CarInspection.CarInspection existedCarInspection = await repository.GetByIdAsync(carInspectionId);
			
			existedCarInspection.UpdateCarInspectionIssueDescription(command.IssueDescription, command.TimeStamp, this.carInspectionValidator);
			
			await repository.UpdateAsync(existedCarInspection);
			
			await this.PublishEvents(existedCarInspection.Events);
			
			repository.Free(carInspectionId);
		}
		
	}
}

