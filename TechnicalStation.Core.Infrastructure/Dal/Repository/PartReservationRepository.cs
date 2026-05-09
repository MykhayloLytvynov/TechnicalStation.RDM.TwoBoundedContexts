using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartReservation;


namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class PartReservationRepository : RepositoryBase<PartReservation>, IPartReservationRepository
	{
	
	
		public PartReservationRepository() : base()
		{
		}
		
		public PartReservationRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, PartReservation partReservation)
		{
			dbCommand.AddParameter("@StockLevelId", partReservation.StockLevelId);
			dbCommand.AddParameter("@PartId", partReservation.PartId);
			dbCommand.AddParameter("@WorkId", partReservation.WorkId);
			dbCommand.AddParameter("@Quantity", partReservation.Quantity);
			dbCommand.AddParameter("@Status", partReservation.Status);
			dbCommand.AddParameter("@ReservedAt", partReservation.ReservedAt);
			dbCommand.AddParameter("@ReservedUntil", partReservation.ReservedUntil);
			dbCommand.AddParameter("@WorkerId", partReservation.WorkerId);
			dbCommand.AddParameter("@ReleasedAt", partReservation.ReleasedAt);
			dbCommand.AddParameter("@ConsumedAt", partReservation.ConsumedAt);
			dbCommand.AddParameter("@Description", partReservation.Description);
			dbCommand.AddParameter("@CreateTime", partReservation.CreateTime);
			dbCommand.AddParameter("@ModifyTime", partReservation.ModifyTime);
			
			
		}
		
		protected async override Task<PartReservation> GetAsync(int id)
		{
			PartReservation partReservation = await base.GetAsync(id);
			
			
			
			return partReservation;
		}
		
		/// <summary>
		/// Method GetByWorkIdAndStockLevelId returns PartReservation.
		/// </summary>
		public virtual async Task<PartReservation> GetByWorkIdAndStockLevelIdAsync(int workId, int stockLevelId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartReservation> collection = await this.databaseContext.ExecuteReaderAsync<PartReservation>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		/// <summary>
		/// Method GetByWorkId returns List<PartReservation>.
		/// </summary>
		public virtual async Task<List<PartReservation>> GetByWorkIdAsync(int workId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "WorkId", "=", $"{workId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartReservation> collection = await this.databaseContext.ExecuteReaderAsync<PartReservation>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByStockLevelId returns List<PartReservation>.
		/// </summary>
		public virtual async Task<List<PartReservation>> GetByStockLevelIdAsync(int stockLevelId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StockLevelId", "=", $"{stockLevelId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<PartReservation> collection = await this.databaseContext.ExecuteReaderAsync<PartReservation>(command);
			
			return collection;
			
		}
		
		
		
		public virtual async Task<PartReservation> AssignToWorkPartReservationAsync(int partReservationId , int workId)
		{
			// Define the procedure.
			string queryCommand = string.Format("AssignToWorkPartReservation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partReservationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@WorkId", workId);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partReservationId);
		}
		
		public virtual async Task<PartReservation> ConsumePartReservationAsync(int partReservationId , int consumedQuantity, DateTime consumedAt)
		{
			// Define the procedure.
			string queryCommand = string.Format("ConsumePartReservation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partReservationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ConsumedQuantity", consumedQuantity);
			sqlCommand.AddParameter("@ConsumedAt", consumedAt);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partReservationId);
		}
		
		public virtual async Task<PartReservation> ReleasePartReservationAsync(int partReservationId , int releasedQuantity, DateTime releasedAt)
		{
			// Define the procedure.
			string queryCommand = string.Format("ReleasePartReservation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partReservationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ReleasedQuantity", releasedQuantity);
			sqlCommand.AddParameter("@ReleasedAt", releasedAt);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partReservationId);
		}
		
		public virtual async Task<PartReservation> MarkAsExpiredPartReservationAsync(int partReservationId )
		{
			// Define the procedure.
			string queryCommand = string.Format("MarkAsExpiredPartReservation", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", partReservationId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(partReservationId);
		}
		
		
		
	}
}

