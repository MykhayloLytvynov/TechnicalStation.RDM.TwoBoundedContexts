using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location;
using TechnicalStation.Inventory.Application.Commands.Location.Base;
using TechnicalStation.Inventory.Application.Commands.Location.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Modify
{
	public class ModifyLocationCommandHandler : LocationCommandHandlerBase<ModifyLocationCommand>
	{
		private ILocationValidator locationValidator;
		private ILocationRepository locationRepository;
		
		public ModifyLocationCommandHandler(ILocationRepository locationRepository ) : base(locationRepository)
		{
			this.locationRepository = locationRepository;
			this.locationValidator = new LocationValidator(locationRepository );
		}
		
		public override async Task Handle(ModifyLocationCommand command)
		{
			int locationId = command.LocationId;
			
			Domain.Location.Location existedLocation = await repository.GetByIdAsync(locationId);
			
			existedLocation.UpdateLocation(command.Name, command.Description, command.Address, command.ModifyTime, this.locationValidator);
			
			await this.locationRepository.UpdateAsync(existedLocation);
			
			await this.PublishEvents(existedLocation.Events);
			
			repository.Free(locationId);
		}
		
	}
}

