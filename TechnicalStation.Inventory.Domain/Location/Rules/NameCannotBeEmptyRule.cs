using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Location.Rules
{

	public class NameCannotBeEmptyRule : IRule
	{
		string name;
		
		
		public NameCannotBeEmptyRule(string name)
		{
			this.name = name;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(name);
		
		public string Message => "Location name cannot be empty.";
	}
}

