using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Register
{
	[Serializable]
	public class RegisterSupplierCommand : CommandBase
	{
		public string Name { get; }
		public string ContactPerson { get; }
		public string Address { get; }
		public string PhoneNumber { get; }
		public string Email { get; }
		public string Website { get; }
		public bool IsActive { get; }
		
		
		public RegisterSupplierCommand(ConnectionInfo connectionInfo, string name, string contactPerson, string address, string phoneNumber, string email, string website, bool isActive)
		: base(connectionInfo)
		{
			this.Name = name;
			this.ContactPerson = contactPerson;
			this.Address = address;
			this.PhoneNumber = phoneNumber;
			this.Email = email;
			this.Website = website;
			this.IsActive = isActive;
			
		}
	}
}

