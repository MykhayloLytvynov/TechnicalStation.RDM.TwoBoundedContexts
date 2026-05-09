using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Part.Rules
{

	public class PartNameCannotBeEmptyRule : IRule
	{
		string name;
		
		
		public PartNameCannotBeEmptyRule(string name)
		{
			this.name = name;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(name);
		
		public string Message => "Part name cannot be empty.";
	}
}

