using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;
using TechnicalStation.Core.Domain.CarInspectionFinding;


namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
	public class CarInspectionTaskRepository : RepositoryBase<CarInspectionTask>, ICarInspectionTaskRepository
	{
		ICarInspectionFindingRepository carInspectionFindingRepository;
		
		
		public CarInspectionTaskRepository() : base()
		{
		}
		
		public CarInspectionTaskRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
			this.carInspectionFindingRepository = new CarInspectionFindingRepository(databaseContext);
			
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, CarInspectionTask carInspectionTask)
		{
			dbCommand.AddParameter("@CarInspectionId", carInspectionTask.CarInspectionId);
			dbCommand.AddParameter("@WorkerId", carInspectionTask.WorkerId);
			dbCommand.AddParameter("@CarSystem", carInspectionTask.CarSystem);
			dbCommand.AddParameter("@CarSubSystem", carInspectionTask.CarSubSystem);
			dbCommand.AddParameter("@CarInspectionTaskStatus", carInspectionTask.CarInspectionTaskStatus);
			dbCommand.AddParameter("@ScheduledDateTime", carInspectionTask.ScheduledDateTime);
			dbCommand.AddParameter("@ActualStartDateTime", carInspectionTask.ActualStartDateTime);
			dbCommand.AddParameter("@ActualFinishDateTime", carInspectionTask.ActualFinishDateTime);
			dbCommand.AddParameter("@RequiredExpertise", carInspectionTask.RequiredExpertise);
			dbCommand.AddParameter("@CreateTime", carInspectionTask.CreateTime);
			dbCommand.AddParameter("@ModifyTime", carInspectionTask.ModifyTime);
			
			
		}
		
		protected async override Task<CarInspectionTask> GetAsync(int id)
		{
            Console.WriteLine($"GetAsync. {this.GetType().Name}. IsCacheable:{this.isCacheable}");
            CarInspectionTask carInspectionTask = await base.GetAsync(id);
			
			List<CarInspectionFinding> carInspectionFindingCollection = await this.carInspectionFindingRepository.GetCollectionByCarInspectionTaskIdAsync(id);
			carInspectionTask.CarInspectionFindingCollection.AddRange(carInspectionFindingCollection);
			
			
			return carInspectionTask;
		}
		
		/// <summary>
		/// Method GetByCarInspectionIdAndSystemAndSubSystem returns CarInspectionTask.
		/// </summary>
		public virtual async Task<CarInspectionTask> GetByCarInspectionIdAndSystemAndSubSystemAsync(int carInspectionId, string carSystem, string carSubSystem)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarInspectionId", "=", $"{carInspectionId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarSystem", "=", $"'{carSystem}'", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarSubSystem", "=", $"'{carSubSystem}'", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<CarInspectionTask> collection = await this.databaseContext.ExecuteReaderAsync<CarInspectionTask>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<CarInspectionTask> UpdateCarInspectionTaskWorkerIdAsync(int carInspectionTaskId, int workerId)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}WorkerId", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionTaskId);
			sqlCommand.AddParameter("@WorkerId", workerId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionTaskId);
		}
		public virtual async Task<CarInspectionTask> UpdateCarInspectionTaskRequiredExpertiseAsync(int carInspectionTaskId, string requiredExpertise)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}RequiredExpertise", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionTaskId);
			sqlCommand.AddParameter("@RequiredExpertise", requiredExpertise);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionTaskId);
		}
		
		public virtual async Task<CarInspectionTask> ScheduleInspectionTaskAsync(int carInspectionTaskId, DateTime? scheduledDateTime)
		{
			// Define the procedure.
			string queryCommand = string.Format("ScheduleInspectionTask", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionTaskId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ScheduledDateTime", scheduledDateTime.Value);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionTaskId);
		}
		
		public virtual async Task<CarInspectionTask> StartInspectionTaskAsync(int carInspectionTaskId, DateTime? actualStartDateTime)
		{
			// Define the procedure.
			string queryCommand = string.Format("StartInspectionTask", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionTaskId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ActualStartDateTime", actualStartDateTime.Value);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionTaskId);
		}
		
		public virtual async Task<CarInspectionTask> FinishInspectionTaskAsync(int carInspectionTaskId, DateTime? actualFinishDateTime)
		{
			// Define the procedure.
			string queryCommand = string.Format("FinishInspectionTask", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", carInspectionTaskId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ActualFinishDateTime", actualFinishDateTime.Value);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(carInspectionTaskId);
		}
		
		
		
	}
}

