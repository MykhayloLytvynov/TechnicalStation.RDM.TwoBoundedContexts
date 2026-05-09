using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Register
{
	public class RegisterCarInspectionCommand : CommandBase
	{
		public int OrderId { get; }
		public string IssueDescription { get; }
		public string CustomerConcerns { get; }
		public CarInspectionType CarInspectionType { get; }
		
		
		public RegisterCarInspectionCommand(ConnectionInfo connectionInfo, int orderId, string issueDescription, string customerConcerns, CarInspectionType carInspectionType)
		: base(connectionInfo)
		{
			this.OrderId = orderId;
			this.IssueDescription = issueDescription;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
		}
	}
}

