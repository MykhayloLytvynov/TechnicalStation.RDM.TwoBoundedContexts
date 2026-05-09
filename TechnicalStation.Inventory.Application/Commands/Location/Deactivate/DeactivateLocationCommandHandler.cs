using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location;
using TechnicalStation.Inventory.Application.Commands.Location.Base;
using TechnicalStation.Inventory.Application.Commands.Location.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Deactivate
{
	public class DeactivateLocationCommandHandler : LocationCommandHandlerBase<DeactivateLocationCommand>
	{
		private ILocationValidator locationValidator;
		private ILocationRepository locationRepository;
		
		public DeactivateLocationCommandHandler(ILocationRepository locationRepository ) : base(locationRepository)
		{
			this.locationRepository = locationRepository;
			this.locationValidator = new LocationValidator(locationRepository );
		}
		
		public override async Task Handle(DeactivateLocationCommand command)
		{
			int locationId = command.LocationId;
			
			Domain.Location.Location existedLocation = await repository.GetByIdAsync(locationId);
			
			existedLocation.DeactivateLocation(command.ModifyTime, this.locationValidator);
			
			await this.locationRepository.DeactivateLocationAsync(command.LocationId);
			
			await this.PublishEvents(existedLocation.Events);
			
			repository.Free(locationId);
		}
		
	}
}

