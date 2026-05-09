using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface ICarInspectionFindingRepository : IRepository<CarInspectionFinding>
	{
		/// <summary>
		/// Method GetCollectionByCarInspectionTaskId returns List<CarInspectionFinding>.
		/// </summary>
		Task<List<CarInspectionFinding>> GetCollectionByCarInspectionTaskIdAsync(int carInspectionTaskId);
		
		/// <summary>
		/// Method GetByCarInspectionTaskIdAndComponent returns CarInspectionFinding.
		/// </summary>
		Task<CarInspectionFinding> GetByCarInspectionTaskIdAndComponentAsync(int carInspectionTaskId, string component);
		
		
		
	}
}

