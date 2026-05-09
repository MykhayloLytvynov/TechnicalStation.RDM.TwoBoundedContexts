using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Contract.Dal
{
	public interface ILocationRepository : IRepository<Location>
	{
		/// <summary>
		/// Method GetByCode returns Location.
		/// </summary>
		Task<Location> GetByCodeAsync(string code);
		
		/// <summary>
		/// Method GetByType returns List<Location>.
		/// </summary>
		Task<List<Location>> GetByTypeAsync(LocationType locationType);
		
		Task<Location> UpdateLocationCodeAsync(int locationId, string code);
		
		Task<Location> ActivateLocationAsync(int locationId );
		
		Task<Location> DeactivateLocationAsync(int locationId );
		
		
		
	}
}

