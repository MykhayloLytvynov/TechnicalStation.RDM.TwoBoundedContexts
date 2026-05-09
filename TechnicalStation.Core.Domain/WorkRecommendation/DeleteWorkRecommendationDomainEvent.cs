using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class DeleteWorkRecommendationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteWorkRecommendationDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

