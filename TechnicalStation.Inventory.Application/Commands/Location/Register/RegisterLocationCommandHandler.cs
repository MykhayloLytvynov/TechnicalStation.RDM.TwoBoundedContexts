using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Register
{
	public class RegisterLocationCommandHandler : LocationCommandHandlerBase<RegisterLocationCommand, RegisterLocationCommandResult>
	{
		private ILocationValidator locationValidator;
		
		public RegisterLocationCommandHandler(ILocationRepository locationRepository ) : base(locationRepository)
		{
			this.locationValidator = new LocationValidator(locationRepository );
		}
		
		public override async Task<RegisterLocationCommandResult> Handle(RegisterLocationCommand command)
		{
			Domain.Location.Location location = new Domain.Location.Location(command.Code,
			command.Name,
			command.Description,
			command.LocationType,
			command.Address,
			command.IsActive,
			this.locationValidator);
			
			await repository.AddAsync(location);
			
			location.CommitCreation(location.Id);
			
			await this.PublishEvents(location.Events);
			
			Domain.Location.Location existingLocation = await repository.GetByIdAsync(location.Id, false);
			
			await this.PublishEvents(location.Events);
			
			return new RegisterLocationCommandResult(existingLocation.Id,
			existingLocation.ModifyTime);
		}
		
	}
}

