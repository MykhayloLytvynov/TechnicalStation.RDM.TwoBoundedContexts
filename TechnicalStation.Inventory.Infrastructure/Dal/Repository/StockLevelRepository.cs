using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class StockLevelRepository : RepositoryBase<StockLevel>, IStockLevelRepository
	{
	
	
		public StockLevelRepository() : base()
		{
		}
		
		public StockLevelRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, StockLevel stockLevel)
		{
			dbCommand.AddParameter("@PartId", stockLevel.PartId);
			dbCommand.AddParameter("@SupplyItemId", stockLevel.SupplyItemId);
			dbCommand.AddParameter("@LocationId", stockLevel.LocationId);
			dbCommand.AddParameter("@QuantityAvailable", stockLevel.QuantityAvailable);
			dbCommand.AddParameter("@QuantityReserved", stockLevel.QuantityReserved);
			dbCommand.AddParameter("@CreateTime", stockLevel.CreateTime);
			dbCommand.AddParameter("@ModifyTime", stockLevel.ModifyTime);
			
			
		}
		
		protected async override Task<StockLevel> GetAsync(int id)
		{
			StockLevel stockLevel = await base.GetAsync(id);
			
			
			
			return stockLevel;
		}
		
		/// <summary>
		/// Method GetByPartIdAndSupplyItemIdAndLocationId returns StockLevel.
		/// </summary>
		public virtual async Task<StockLevel> GetByPartIdAndSupplyItemIdAndLocationIdAsync(int partId, int supplyItemId, int locationId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartId", "=", $"{partId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "SupplyItemId", "=", $"{supplyItemId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "LocationId", "=", $"{locationId}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<StockLevel> collection = await this.databaseContext.ExecuteReaderAsync<StockLevel>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		/// <summary>
		/// Method GetAvailableStockByPartIdAndLocation returns List<StockLevel>.
		/// </summary>
		public virtual async Task<List<StockLevel>> GetAvailableStockByPartIdAndLocationAsync(int partId, int locationId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartId", "=", $"{partId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "LocationId", "=", $"{locationId}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<StockLevel> collection = await this.databaseContext.ExecuteReaderAsync<StockLevel>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetReservedStockByPartIdAndLocation returns List<StockLevel>.
		/// </summary>
		public virtual async Task<List<StockLevel>> GetReservedStockByPartIdAndLocationAsync(int partId, int locationId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartId", "=", $"{partId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "LocationId", "=", $"{locationId}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<StockLevel> collection = await this.databaseContext.ExecuteReaderAsync<StockLevel>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetStockBelowThreshold returns List<StockLevel>.
		/// </summary>
		public virtual async Task<List<StockLevel>> GetStockBelowThresholdAsync(int partId, int locationId, int threshold)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartId", "=", $"{partId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "LocationId", "=", $"{locationId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Threshold", "=", $"{threshold}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<StockLevel> collection = await this.databaseContext.ExecuteReaderAsync<StockLevel>(command);
			
			return collection;
			
		}
		
		
		
		public virtual async Task<StockLevel> IncreaseStockAsync(int stockLevelId , int quantity)
		{
			// Define the procedure.
			string queryCommand = string.Format("IncreaseStock", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		public virtual async Task<StockLevel> DecreaseStockAsync(int stockLevelId , int quantity)
		{
			// Define the procedure.
			string queryCommand = string.Format("DecreaseStock", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		public virtual async Task<StockLevel> ReserveStockAsync(int stockLevelId , int quantity)
		{
			// Define the procedure.
			string queryCommand = string.Format("ReserveStock", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		public virtual async Task<StockLevel> ReleaseReservationAsync(int stockLevelId , int quantity)
		{
			// Define the procedure.
			string queryCommand = string.Format("ReleaseReservation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		public virtual async Task<StockLevel> ConsumeReservedAsync(int stockLevelId , int quantity)
		{
			// Define the procedure.
			string queryCommand = string.Format("ConsumeReserved", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		public virtual async Task<StockLevel> TransferStockAsync(int stockLevelId , int quantity, int targetLocationId)
		{
			// Define the procedure.
			string queryCommand = string.Format("TransferStock", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", stockLevelId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@Quantity", quantity);
			sqlCommand.AddParameter("@TargetLocationId", targetLocationId);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(stockLevelId);
		}
		
		
		
	}
}

