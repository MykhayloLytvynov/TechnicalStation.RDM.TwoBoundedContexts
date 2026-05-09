using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class AssignToWorkPartReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int OldWorkId { get; }
		public int WorkId { get; }
		public int WorkerId { get; }
		
		
		public AssignToWorkPartReservationDomainEvent(int id, DateTime modifyTime, int stockLevelId, int oldWorkId, int workId, int workerId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.OldWorkId = oldWorkId;
			this.WorkId = workId;
			this.WorkerId = workerId;
			
		}
	}
}

