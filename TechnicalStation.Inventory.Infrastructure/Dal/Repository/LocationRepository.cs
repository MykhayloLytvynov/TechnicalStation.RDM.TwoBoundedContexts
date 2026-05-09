using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Location;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class LocationRepository : RepositoryBase<Location>, ILocationRepository
	{
	
	
		public LocationRepository() : base()
		{
		}
		
		public LocationRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, Location location)
		{
			dbCommand.AddParameter("@Code", location.Code);
			dbCommand.AddParameter("@Name", location.Name);
			dbCommand.AddParameter("@Description", location.Description);
			dbCommand.AddParameter("@LocationType", location.LocationType);
			dbCommand.AddParameter("@Address", location.Address);
			dbCommand.AddParameter("@IsActive", location.IsActive);
			dbCommand.AddParameter("@CreateTime", location.CreateTime);
			dbCommand.AddParameter("@ModifyTime", location.ModifyTime);
			
			
		}
		
		protected async override Task<Location> GetAsync(int id)
		{
			Location location = await base.GetAsync(id);
			
			
			
			return location;
		}
		
		/// <summary>
		/// Method GetByCode returns Location.
		/// </summary>
		public virtual async Task<Location> GetByCodeAsync(string code)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Code", "=", $"'{code}'", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<Location> collection = await this.databaseContext.ExecuteReaderAsync<Location>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		/// <summary>
		/// Method GetByType returns List<Location>.
		/// </summary>
		public virtual async Task<List<Location>> GetByTypeAsync(LocationType locationType)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "LocationType", "=", $"{locationType}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<Location> collection = await this.databaseContext.ExecuteReaderAsync<Location>(command);
			
			return collection;
			
		}
		
		public virtual async Task<Location> UpdateLocationCodeAsync(int locationId, string code)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}Code", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", locationId);
			sqlCommand.AddParameter("@Code", code);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(locationId);
		}
		
		public virtual async Task<Location> ActivateLocationAsync(int locationId )
		{
			// Define the procedure.
			string queryCommand = string.Format("ActivateLocation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", locationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(locationId);
		}
		
		public virtual async Task<Location> DeactivateLocationAsync(int locationId )
		{
			// Define the procedure.
			string queryCommand = string.Format("DeactivateLocation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", locationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(locationId);
		}
		
		
		
	}
}

