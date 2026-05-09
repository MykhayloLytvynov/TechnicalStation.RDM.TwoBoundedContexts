using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface ICarInspectionRepository : IRepository<CarInspection>
	{
		/// <summary>
		/// Method GetByOrderIdAndIssueDescription returns CarInspection.
		/// </summary>
		Task<CarInspection> GetByOrderIdAndIssueDescriptionAsync(int orderId, string issueDescription);
		
		Task<CarInspection> UpdateIssueDescriptionAsync(int carInspectionId, string issueDescription);
		
		
	}
}

