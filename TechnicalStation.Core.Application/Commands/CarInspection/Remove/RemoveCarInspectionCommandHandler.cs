using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspection.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Remove
{
	public class RemoveCarInspectionCommandHandler : CarInspectionCommandHandlerBase<RemoveCarInspectionCommand>
	{
	
		public RemoveCarInspectionCommandHandler(ICarInspectionRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveCarInspectionCommand command)
		{
			int carInspectionId = command.CarInspectionId;
			
			Domain.CarInspection.CarInspection carInspectionToRemove = await this.checkIfExists.Execute(carInspectionId);
			carInspectionToRemove.DeleteCarInspection();
			
			await repository.DeleteAsync(carInspectionId);
			
			await this.PublishEvents(carInspectionToRemove.Events);
		}
	}
}

