using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartConsumption;


namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class PartConsumptionRepository : RepositoryBase<PartConsumption>, IPartConsumptionRepository
	{
	
	
		public PartConsumptionRepository() : base()
		{
		}
		
		public PartConsumptionRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, PartConsumption partConsumption)
		{
			dbCommand.AddParameter("@StockLevelId", partConsumption.StockLevelId);
			dbCommand.AddParameter("@PartId", partConsumption.PartId);
			dbCommand.AddParameter("@WorkId", partConsumption.WorkId);
			dbCommand.AddParameter("@Quantity", partConsumption.Quantity);
			dbCommand.AddParameter("@Status", partConsumption.Status);
			dbCommand.AddParameter("@PartReservationId", partConsumption.PartReservationId);
			dbCommand.AddParameter("@WorkerId", partConsumption.WorkerId);
			dbCommand.AddParameter("@ConsumedAt", partConsumption.ConsumedAt);
			dbCommand.AddParameter("@ConfirmedAt", partConsumption.ConfirmedAt);
			dbCommand.AddParameter("@UnitCost", partConsumption.UnitCost);
			dbCommand.AddParameter("@Notes", partConsumption.Notes);
			dbCommand.AddParameter("@InventoryTransactionId", partConsumption.InventoryTransactionId);
			dbCommand.AddParameter("@CreateTime", partConsumption.CreateTime);
			dbCommand.AddParameter("@ModifyTime", partConsumption.ModifyTime);
			
			
		}
		
		protected async override Task<PartConsumption> GetAsync(int id)
		{
			PartConsumption partConsumption = await base.GetAsync(id);
			
			
			
			return partConsumption;
		}
		
		/// <summary>
		/// Method GetByWorkIdAndStockLevelIdAndStatus returns PartConsumption.
		/// </summary>
		public virtual async Task<PartConsumption> GetByWorkIdAndStockLevelIdAndStatusAsync(int workId, int stockLevelId, PartConsumptionStatus status)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Status", "=", $"{Convert.ToByte(status)}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		/// <summary>
		/// Method GetByWorkId returns List<PartConsumption>.
		/// </summary>
		public virtual async Task<List<PartConsumption>> GetByWorkIdAsync(int workId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByStockLevelId returns List<PartConsumption>.
		/// </summary>
		public virtual async Task<List<PartConsumption>> GetByStockLevelIdAsync(int stockLevelId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByPartReservationId returns List<PartConsumption>.
		/// </summary>
		public virtual async Task<List<PartConsumption>> GetByPartReservationIdAsync(int partReservationId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartReservationId", "=", $"{partReservationId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByStatus returns List<PartConsumption>.
		/// </summary>
		public virtual async Task<List<PartConsumption>> GetByStatusAsync(PartConsumptionStatus status)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Status", "=", $"{status}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByInventoryTransactionId returns PartConsumption.
		/// </summary>
		public virtual async Task<PartConsumption> GetByInventoryTransactionIdAsync(string inventoryTransactionId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "InventoryTransactionId", "=", $"'{inventoryTransactionId}'", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartConsumption> collection = await this.databaseContext.ExecuteReaderAsync<PartConsumption>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		
		
		public virtual async Task<PartConsumption> ConfirmPartConsumptionAsync(int partConsumptionId , DateTime confirmedAt, int inventoryTransactionId)
		{
			// Define the procedure.
			string queryCommand = string.Format("ConfirmPartConsumption", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partConsumptionId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ConfirmedAt", confirmedAt);
			sqlCommand.AddParameter("@InventoryTransactionId", inventoryTransactionId);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partConsumptionId);
		}
		
		public virtual async Task<PartConsumption> MarkAsFailedPartConsumptionAsync(int partConsumptionId , string failureReason)
		{
			// Define the procedure.
			string queryCommand = string.Format("MarkAsFailedPartConsumption", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partConsumptionId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@FailureReason", failureReason);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partConsumptionId);
		}
		
		
		
	}
}

