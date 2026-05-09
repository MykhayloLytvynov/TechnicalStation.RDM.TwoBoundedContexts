using System;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.ModifyIssueDescription
{
	public class ModifyCarInspectionIssueDescriptionCommandResult
	{
		public int CarInspectionId { get; }
		public DateTime ModifyTime { get; }
		public string IssueDescription { get; }
		
		
		public ModifyCarInspectionIssueDescriptionCommandResult(int carInspectionId, DateTime modifyTime, string issueDescription)
		{
			this.CarInspectionId = carInspectionId;
			this.ModifyTime = modifyTime;
			this.IssueDescription = issueDescription;
			
		}
	}
}

