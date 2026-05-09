using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.Customer.Rules
{

	public class AddressCannotBeEmptyRule : IRule
	{
		string address;
		
		
		public AddressCannotBeEmptyRule(string address)
		{
			this.address = address;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(address);
		
		public string Message => "Address cannot be empty.";
	}
}

