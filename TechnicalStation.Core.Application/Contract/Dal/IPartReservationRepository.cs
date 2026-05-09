using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Contract.Dal
{
	public interface IPartReservationRepository : IRepository<PartReservation>
	{
		/// <summary>
		/// Method GetByWorkIdAndStockLevelId returns PartReservation.
		/// </summary>
		Task<PartReservation> GetByWorkIdAndStockLevelIdAsync(int workId, int stockLevelId);
		
		/// <summary>
		/// Method GetByWorkId returns List<PartReservation>.
		/// </summary>
		Task<List<PartReservation>> GetByWorkIdAsync(int workId);
		
		/// <summary>
		/// Method GetByStockLevelId returns List<PartReservation>.
		/// </summary>
		Task<List<PartReservation>> GetByStockLevelIdAsync(int stockLevelId);
		
		
		
		Task<PartReservation> AssignToWorkPartReservationAsync(int partReservationId , int workId);
		
		Task<PartReservation> ConsumePartReservationAsync(int partReservationId , int consumedQuantity, DateTime consumedAt);
		
		Task<PartReservation> ReleasePartReservationAsync(int partReservationId , int releasedQuantity, DateTime releasedAt);
		
		Task<PartReservation> MarkAsExpiredPartReservationAsync(int partReservationId );
		
		
		
	}
}

