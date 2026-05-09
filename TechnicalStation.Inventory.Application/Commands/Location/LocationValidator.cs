using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location
{
	public class LocationValidator : ILocationValidator
	{
		private CheckIfLocationExistsActivity checkIfLocationExistsActivity;
		
		
		public LocationValidator(ILocationRepository locationRepository )
		{
			this.checkIfLocationExistsActivity = new CheckIfLocationExistsActivity(locationRepository);
			
		}
		
		public async Task Validate(Domain.Location.Location location)
		{
		
			await this.checkIfLocationExistsActivity.Execute(location, true);
		}
	}
}

