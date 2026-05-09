using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class UpdateWorkRecommendationCustomerApprovalNotesDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CustomerApprovalNotes { get; }
		
		
		public UpdateWorkRecommendationCustomerApprovalNotesDomainEvent(int id, DateTime modifyTime, string customerApprovalNotes)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CustomerApprovalNotes = customerApprovalNotes;
			
		}
	}
}

