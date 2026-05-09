using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class CompleteWorkOnWorkRecommendationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int WorkId { get; }
		
		
		public CompleteWorkOnWorkRecommendationDomainEvent(int id, DateTime modifyTime, int workId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.WorkId = workId;
			
		}
	}
}

