using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class CarInspectionRepository : RepositoryBase<CarInspection>, ICarInspectionRepository
	{
	
	
		public CarInspectionRepository() : base()
		{
		}
		
		public CarInspectionRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, CarInspection carInspection)
		{
			dbCommand.AddParameter("@OrderId", carInspection.OrderId);
			dbCommand.AddParameter("@IssueDescription", carInspection.IssueDescription);
			dbCommand.AddParameter("@CustomerConcerns", carInspection.CustomerConcerns);
			dbCommand.AddParameter("@CarInspectionType", carInspection.CarInspectionType);
			dbCommand.AddParameter("@CarInspectionStatus", carInspection.CarInspectionStatus);
			dbCommand.AddParameter("@ScheduledDate", carInspection.ScheduledDate);
			dbCommand.AddParameter("@ActualStartDate", carInspection.ActualStartDate);
			dbCommand.AddParameter("@ActualCompleteDate", carInspection.ActualCompleteDate);
			dbCommand.AddParameter("@CreateTime", carInspection.CreateTime);
			dbCommand.AddParameter("@ModifyTime", carInspection.ModifyTime);
			
			
		}
		
		protected async override Task<CarInspection> GetAsync(int id)
		{
			CarInspection carInspection = await base.GetAsync(id);
			
			
			
			return carInspection;
		}
		
		/// <summary>
		/// Method GetByOrderIdAndIssueDescription returns CarInspection.
		/// </summary>
		public virtual async Task<CarInspection> GetByOrderIdAndIssueDescriptionAsync(int orderId, string issueDescription)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "OrderId", "=", $"{orderId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "IssueDescription", "=", $"'{issueDescription}'", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<CarInspection> collection = await this.databaseContext.ExecuteReaderAsync<CarInspection>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<CarInspection> UpdateIssueDescriptionAsync(int carInspectionId, string issueDescription)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}IssueDescription", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionId);
			sqlCommand.AddParameter("@IssueDescription", issueDescription);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionId);
		}
		
		
	}
}

