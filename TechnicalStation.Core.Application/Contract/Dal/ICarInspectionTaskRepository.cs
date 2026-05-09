using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface ICarInspectionTaskRepository : IRepository<CarInspectionTask>
	{
		/// <summary>
		/// Method GetByCarInspectionIdAndSystemAndSubSystem returns CarInspectionTask.
		/// </summary>
		Task<CarInspectionTask> GetByCarInspectionIdAndSystemAndSubSystemAsync(int carInspectionId, string carSystem, string carSubSystem);
		
		Task<CarInspectionTask> UpdateCarInspectionTaskWorkerIdAsync(int carInspectionTaskId, int workerId);
		Task<CarInspectionTask> UpdateCarInspectionTaskRequiredExpertiseAsync(int carInspectionTaskId, string requiredExpertise);
		
		Task<CarInspectionTask> ScheduleInspectionTaskAsync(int carInspectionTaskId, DateTime? scheduledDateTime);
		
		Task<CarInspectionTask> StartInspectionTaskAsync(int carInspectionTaskId, DateTime? actualStartDateTime);
		
		Task<CarInspectionTask> FinishInspectionTaskAsync(int carInspectionTaskId, DateTime? actualFinishDateTime);
		
		
		
	}
}

