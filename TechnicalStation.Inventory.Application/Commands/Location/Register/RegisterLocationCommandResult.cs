using System;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Register
{
	public class RegisterLocationCommandResult
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public RegisterLocationCommandResult(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

