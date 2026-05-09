using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class PartRepository : RepositoryBase<Part>, IPartRepository
	{
		
		public PartRepository() : base()
		{
		}
		
		public PartRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, Part part)
		{
			dbCommand.AddParameter("@Sku", part.Sku);
			dbCommand.AddParameter("@Name", part.Name);
			dbCommand.AddParameter("@Description", part.Description);
			dbCommand.AddParameter("@Manufacturer", part.Manufacturer);
			dbCommand.AddParameter("@Category", part.Category);
			dbCommand.AddParameter("@ReorderThreshold", part.ReorderThreshold);
			dbCommand.AddParameter("@OptimalStockLevel", part.OptimalStockLevel);
			dbCommand.AddParameter("@IsActive", part.IsActive);
			dbCommand.AddParameter("@CreateTime", part.CreateTime);
			dbCommand.AddParameter("@ModifyTime", part.ModifyTime);
			
			
		}
		
		protected async override Task<Part> GetAsync(int id)
		{
			Part part = await base.GetAsync(id);
			
			
			
			return part;
		}
		
		/// <summary>
		/// Method GetBySku returns Part.
		/// </summary>
		public virtual async Task<Part> GetBySkuAsync(string sku)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Sku", "=", $"'{sku}'", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<Part> collection = await this.databaseContext.ExecuteReaderAsync<Part>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<Part> UpdatePartSkuAsync(int partId, string sku)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}Sku", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partId);
			sqlCommand.AddParameter("@Sku", sku);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partId);
		}
		public virtual async Task<Part> UpdatePartReorderThresholdAsync(int partId, int reorderThreshold)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}ReorderThreshold", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partId);
			sqlCommand.AddParameter("@ReorderThreshold", reorderThreshold);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partId);
		}

		public virtual async Task<Part> UpdatePartOptimalStockLevelAsync(int partId, int optimalStockLevel)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}OptimalStockLevel", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partId);
			sqlCommand.AddParameter("@OptimalStockLevel", optimalStockLevel);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partId);
		}
		
		public virtual async Task<Part> ActivatePartAsync(int partId )
		{
			// Define the procedure.
			string queryCommand = string.Format("ActivatePart", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partId);
		}
		
		public virtual async Task<Part> DeactivatePartAsync(int partId )
		{
			// Define the procedure.
			string queryCommand = string.Format("DeactivatePart", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partId);
		}
		
		
		
	}
}

