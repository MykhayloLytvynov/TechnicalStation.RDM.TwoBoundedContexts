using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface IWorkRecommendationRepository : IRepository<WorkRecommendation>
	{
		/// <summary>
		/// Method GetByCarInspectionFindingId returns WorkRecommendation.
		/// </summary>
		Task<WorkRecommendation> GetByCarInspectionFindingIdAsync(int carInspectionFindingId);
		
		Task<WorkRecommendation> UpdateCustomerApprovalNotesAsync(int workRecommendationId, string customerApprovalNotes);
		
		
	}
}

