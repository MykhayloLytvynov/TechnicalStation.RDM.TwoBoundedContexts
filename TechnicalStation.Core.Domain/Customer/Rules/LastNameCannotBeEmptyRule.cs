using System;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.Customer.Rules
{

	public class LastNameCannotBeEmptyRule : IRule
	{
		string lastName;
		
		
		public LastNameCannotBeEmptyRule(string lastName)
		{
			this.lastName = lastName;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(lastName);
		
		public string Message => "LastName cannot be empty.";
	}
}

