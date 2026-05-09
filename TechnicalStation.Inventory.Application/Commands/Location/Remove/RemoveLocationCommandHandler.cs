using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Location.Remove
{
	public class RemoveLocationCommandHandler : LocationCommandHandlerBase<RemoveLocationCommand>
	{
	
		public RemoveLocationCommandHandler(ILocationRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveLocationCommand command)
		{
			int locationId = command.LocationId;
			
			Domain.Location.Location locationToRemove = await this.checkIfExists.Execute(locationId);
			locationToRemove.DeleteLocation();
			
			await repository.DeleteAsync(locationId);
			
			await this.PublishEvents(locationToRemove.Events);
		}
	}
}

