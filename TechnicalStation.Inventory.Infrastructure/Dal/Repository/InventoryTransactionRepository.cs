using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class InventoryTransactionRepository : RepositoryBase<InventoryTransaction>, IInventoryTransactionRepository
	{
	
	
		public InventoryTransactionRepository() : base()
		{
		}
		
		public InventoryTransactionRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, InventoryTransaction inventoryTransaction)
		{
			dbCommand.AddParameter("@TransactionType", inventoryTransaction.TransactionType);
			dbCommand.AddParameter("@TransactionStatus", inventoryTransaction.TransactionStatus);
			dbCommand.AddParameter("@ReversedTransactionId", inventoryTransaction.ReversedTransactionId);
			dbCommand.AddParameter("@StockLevelId", inventoryTransaction.StockLevelId);
			dbCommand.AddParameter("@Quantity", inventoryTransaction.Quantity);
			dbCommand.AddParameter("@WorkId", inventoryTransaction.WorkId);
			dbCommand.AddParameter("@TransactionDate", inventoryTransaction.TransactionDate);
			dbCommand.AddParameter("@UnitCost", inventoryTransaction.UnitCost);
			dbCommand.AddParameter("@Notes", inventoryTransaction.Notes);
			dbCommand.AddParameter("@WorkerId", inventoryTransaction.WorkerId);
			dbCommand.AddParameter("@CreateTime", inventoryTransaction.CreateTime);
			dbCommand.AddParameter("@ModifyTime", inventoryTransaction.ModifyTime);
			
			
		}
		
		protected async override Task<InventoryTransaction> GetAsync(int id)
		{
			InventoryTransaction inventoryTransaction = await base.GetAsync(id);
			
			
			
			return inventoryTransaction;
		}
		
		/// <summary>
		/// Method GetByStockLevelIdAndTypeAndWorkIdAndDate returns InventoryTransaction.
		/// </summary>
		public virtual async Task<InventoryTransaction> GetByStockLevelIdAndTypeAndWorkIdAndDateAsync(int stockLevelId, InventoryTransactionType transactionType, int? workId, DateTime transactionDate)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "TransactionType", "=", $"{Convert.ToByte(transactionType)}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "TransactionDate", "=", $"{this.databaseContext.TranslateDate(transactionDate)}", true)); // $"{this.databaseContext.TranslateDate(scheduledDeliveryDate)}", true)


            string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		/// <summary>
		/// Method GetByWorkId returns List<InventoryTransaction>.
		/// </summary>
		public virtual async Task<List<InventoryTransaction>> GetByWorkIdAsync(int workId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByStockLevelId returns List<InventoryTransaction>.
		/// </summary>
		public virtual async Task<List<InventoryTransaction>> GetByStockLevelIdAsync(int stockLevelId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByTransactionType returns List<InventoryTransaction>.
		/// </summary>
		public virtual async Task<List<InventoryTransaction>> GetByTransactionTypeAsync(InventoryTransactionType transactionType)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "TransactionType", "=", $"{transactionType}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByStatus returns List<InventoryTransaction>.
		/// </summary>
		public virtual async Task<List<InventoryTransaction>> GetByStatusAsync(InventoryTransactionStatus status)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Status", "=", $"{status}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByDateRange returns List<InventoryTransaction>.
		/// </summary>
		public virtual async Task<List<InventoryTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StartDate", "=", $"{startDate}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "EndDate", "=", $"{endDate}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<InventoryTransaction> collection = await this.databaseContext.ExecuteReaderAsync<InventoryTransaction>(command);
			
			return collection;
			
		}
		
		public virtual async Task<InventoryTransaction> ReverseInventoryTransactionAsync(int inventoryTransactionId , int reversingTransactionId, string reason, DateTime reversedAt)
		{
			// Define the procedure.
			string queryCommand = string.Format("ReverseInventoryTransaction", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", inventoryTransactionId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ReversingTransactionId", reversingTransactionId);
			sqlCommand.AddParameter("@Reason", reason);
			sqlCommand.AddParameter("@ReversedAt", reversedAt);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(inventoryTransactionId);
		}
		
		public virtual async Task<InventoryTransaction> MarkAsFailedInventoryTransactionAsync(int inventoryTransactionId , string failureReason)
		{
			// Define the procedure.
			string queryCommand = string.Format("MarkAsFailedInventoryTransaction", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", inventoryTransactionId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@FailureReason", failureReason);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(inventoryTransactionId);
		}
		
		public virtual async Task<InventoryTransaction> LinkToWorkInventoryTransactionAsync(int inventoryTransactionId , int workId)
		{
			// Define the procedure.
			string queryCommand = string.Format("LinkToWorkInventoryTransaction", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", inventoryTransactionId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@WorkId", workId);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(inventoryTransactionId);
		}
		
		
		
	}
}

