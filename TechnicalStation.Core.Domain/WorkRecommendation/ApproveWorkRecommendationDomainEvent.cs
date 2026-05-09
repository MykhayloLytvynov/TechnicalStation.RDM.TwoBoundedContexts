using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.WorkRecommendation
{
	public class ApproveWorkRecommendationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public decimal ApprovedCost { get; }
		public string CustomerApprovalNotes { get; }
		
		
		public ApproveWorkRecommendationDomainEvent(int id, DateTime modifyTime, decimal approvedCost, string customerApprovalNotes)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ApprovedCost = approvedCost;
			this.CustomerApprovalNotes = customerApprovalNotes;
			
		}
	}
}

