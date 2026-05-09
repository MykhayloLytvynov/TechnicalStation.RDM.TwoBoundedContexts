using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class RejectWorkRecommendationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CustomerRejectNotes { get; }
		
		
		public RejectWorkRecommendationDomainEvent(int id, DateTime modifyTime, string customerRejectNotes)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CustomerRejectNotes = customerRejectNotes;
			
		}
	}
}

