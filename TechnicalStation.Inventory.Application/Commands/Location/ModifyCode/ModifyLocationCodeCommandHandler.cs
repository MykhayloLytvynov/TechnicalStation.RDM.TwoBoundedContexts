using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location;
using TechnicalStation.Inventory.Application.Commands.Location.Base;
using TechnicalStation.Inventory.Application.Commands.Location.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.ModifyCode
{
	public class ModifyLocationCodeCommandHandler : LocationCommandHandlerBase<ModifyLocationCodeCommand>
	{
		private ILocationValidator locationValidator;
		private ILocationRepository locationRepository;
		
		public ModifyLocationCodeCommandHandler(ILocationRepository locationRepository ) : base(locationRepository)
		{
			this.locationRepository = locationRepository;
			this.locationValidator = new LocationValidator(locationRepository );
		}
		
		public override async Task Handle(ModifyLocationCodeCommand command)
		{
			int locationId = command.LocationId;
			
			Domain.Location.Location existedLocation = await repository.GetByIdAsync(locationId);
			
			existedLocation.UpdateLocationCode(command.Code, command.ModifyTime, this.locationValidator);
			
			await this.locationRepository.UpdateLocationCodeAsync(command.LocationId, command.Code);
			
			await this.PublishEvents(existedLocation.Events);
			
			repository.Free(locationId);
		}
		
	}
}

