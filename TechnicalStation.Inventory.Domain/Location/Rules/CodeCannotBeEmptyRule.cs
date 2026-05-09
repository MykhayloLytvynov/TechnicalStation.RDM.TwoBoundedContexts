using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Location.Rules
{

	public class CodeCannotBeEmptyRule : IRule
	{
		string code;
		
		
		public CodeCannotBeEmptyRule(string code)
		{
			this.code = code;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(code);
		
		public string Message => "Location code cannot be empty.";
	}
}

