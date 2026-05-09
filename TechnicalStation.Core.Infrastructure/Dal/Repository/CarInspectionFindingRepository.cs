using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class CarInspectionFindingRepository : RepositoryBase<CarInspectionFinding>, ICarInspectionFindingRepository
	{
		public CarInspectionFindingRepository() : base()
		{
		}
		
		public CarInspectionFindingRepository(IDatabaseContext databaseContext, bool isCacheable = false) : base(databaseContext, isCacheable)
		{
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, CarInspectionFinding carInspectionFinding)
		{
			dbCommand.AddParameter("@CarInspectionTaskId", carInspectionFinding.CarInspectionTaskId);
			dbCommand.AddParameter("@Component", carInspectionFinding.Component);
			dbCommand.AddParameter("@ComponentCondition", carInspectionFinding.ComponentCondition);
			dbCommand.AddParameter("@Notes", carInspectionFinding.Notes);
			dbCommand.AddParameter("@Measurements", carInspectionFinding.Measurements);
			dbCommand.AddParameter("@CreateTime", carInspectionFinding.CreateTime);
			dbCommand.AddParameter("@ModifyTime", carInspectionFinding.ModifyTime);
			
			
		}
		
		/// <summary>
		/// Method GetCollectionByCarInspectionTaskId returns List<CarInspectionFinding>.
		/// </summary>
		public virtual async Task<List<CarInspectionFinding>> GetCollectionByCarInspectionTaskIdAsync(int carInspectionTaskId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarInspectionTaskId", "=", $"{carInspectionTaskId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<CarInspectionFinding> collection = await this.databaseContext.ExecuteReaderAsync<CarInspectionFinding>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetByCarInspectionTaskIdAndComponent returns CarInspectionFinding.
		/// </summary>
		public virtual async Task<CarInspectionFinding> GetByCarInspectionTaskIdAndComponentAsync(int carInspectionTaskId, string component)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarInspectionTaskId", "=", $"{carInspectionTaskId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Component", "=", $"'{component}'", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<CarInspectionFinding> collection = await this.databaseContext.ExecuteReaderAsync<CarInspectionFinding>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		
	}
}

