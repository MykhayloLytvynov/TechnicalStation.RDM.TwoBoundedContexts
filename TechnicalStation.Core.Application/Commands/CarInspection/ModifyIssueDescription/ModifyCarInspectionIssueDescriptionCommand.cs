using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.ModifyIssueDescription
{
	public class ModifyCarInspectionIssueDescriptionCommand : CommandBase
	{
		public int CarInspectionId { get; }
		public string IssueDescription { get; }
		public DateTime TimeStamp { get; }
		
		
		public ModifyCarInspectionIssueDescriptionCommand(ConnectionInfo connectionInfo, int carInspectionId, string issueDescription, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionId = carInspectionId;
			this.IssueDescription = issueDescription;
			this.TimeStamp = timeStamp;
			
		}
	}
}

