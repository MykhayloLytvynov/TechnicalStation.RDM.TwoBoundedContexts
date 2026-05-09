using System;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Register
{
	public class RegisterCarInspectionCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public RegisterCarInspectionCommandResult(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

