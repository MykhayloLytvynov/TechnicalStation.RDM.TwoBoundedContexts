using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.WorkRecommendation;


namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class WorkRecommendationRepository : RepositoryBase<WorkRecommendation>, IWorkRecommendationRepository
	{
	
	
		public WorkRecommendationRepository() : base()
		{
		}
		
		public WorkRecommendationRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, WorkRecommendation workRecommendation)
		{
			dbCommand.AddParameter("@CarInspectionFindingId", workRecommendation.CarInspectionFindingId);
			dbCommand.AddParameter("@Description", workRecommendation.Description);
			dbCommand.AddParameter("@WorkRecommendationStatus", workRecommendation.WorkRecommendationStatus);
			dbCommand.AddParameter("@WorkRecommendationPriority", workRecommendation.WorkRecommendationPriority);
			dbCommand.AddParameter("@EstimatedCost", workRecommendation.EstimatedCost);
			dbCommand.AddParameter("@EstimatedHours", workRecommendation.EstimatedHours);
			dbCommand.AddParameter("@EstimatedStartDateTime", workRecommendation.EstimatedStartDateTime);
			dbCommand.AddParameter("@IsSafetyCritical", workRecommendation.IsSafetyCritical);
			dbCommand.AddParameter("@ApprovedCost", workRecommendation.ApprovedCost);
			dbCommand.AddParameter("@CustomerApprovalNotes", workRecommendation.CustomerApprovalNotes);
			dbCommand.AddParameter("@CustomerRejectNotes", workRecommendation.CustomerRejectNotes);
			dbCommand.AddParameter("@WorkId", workRecommendation.WorkId);
			dbCommand.AddParameter("@CreateTime", workRecommendation.CreateTime);
			dbCommand.AddParameter("@ModifyTime", workRecommendation.ModifyTime);
			
			
		}
		
		protected async override Task<WorkRecommendation> GetAsync(int id)
		{
			WorkRecommendation workRecommendation = await base.GetAsync(id);
			
			
			
			return workRecommendation;
		}
		
		/// <summary>
		/// Method GetByCarInspectionFindingId returns WorkRecommendation.
		/// </summary>
		public virtual async Task<WorkRecommendation> GetByCarInspectionFindingIdAsync(int carInspectionFindingId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarInspectionFindingId", "=", $"{carInspectionFindingId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<WorkRecommendation> collection = await this.databaseContext.ExecuteReaderAsync<WorkRecommendation>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<WorkRecommendation> UpdateCustomerApprovalNotesAsync(int workRecommendationId, string? customerApprovalNotes)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}CustomerApprovalNotes", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", workRecommendationId);
			sqlCommand.AddParameter("@CustomerApprovalNotes", customerApprovalNotes);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(workRecommendationId);
		}
		
		
	}
}

