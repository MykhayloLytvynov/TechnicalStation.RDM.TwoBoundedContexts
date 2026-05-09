using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspection.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Modify
{
	public class ModifyCarInspectionCommandHandler : CarInspectionCommandHandlerBase<ModifyCarInspectionCommand>
	{
		private ICarInspectionValidator carInspectionValidator;
		
		public ModifyCarInspectionCommandHandler(ICarInspectionRepository carInspectionRepository , IOrderRepository orderRepository) : base(carInspectionRepository)
		{
			this.carInspectionValidator = new CarInspectionValidator(carInspectionRepository , orderRepository);
		}
		
		public override async Task Handle(ModifyCarInspectionCommand command)
		{
			int carInspectionId = command.CarInspectionId;
			
			Domain.CarInspection.CarInspection existedCarInspection = await repository.GetByIdAsync(carInspectionId);
			
			existedCarInspection.UpdateCarInspection(command.CustomerConcerns, command.CarInspectionType, command.TimeStamp, this.carInspectionValidator);
			
			await repository.UpdateAsync(existedCarInspection);
			
			await this.PublishEvents(existedCarInspection.Events);
			
			repository.Free(carInspectionId);
		}
		
	}
}

