using System;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Register
{
	public class RegisterPartConsumptionCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public RegisterPartConsumptionCommandResult(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

