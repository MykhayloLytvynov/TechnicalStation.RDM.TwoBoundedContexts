using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspection
{
	public class UpdateCarInspectionIssueDescriptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string IssueDescription { get; }
		
		
		public UpdateCarInspectionIssueDescriptionDomainEvent(int id, DateTime modifyTime, string issueDescription)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.IssueDescription = issueDescription;
			
		}
	}
}

