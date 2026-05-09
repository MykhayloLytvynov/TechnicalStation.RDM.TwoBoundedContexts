using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Remove
{
	public class RemoveCarInspectionCommand : CommandBase
	{
		public int CarInspectionId { get; }
		
		
		public RemoveCarInspectionCommand(ConnectionInfo connectionInfo, int carInspectionId)
		: base(connectionInfo)
		{
			this.CarInspectionId = carInspectionId;
			
		}
	}
}

