using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supplier.Rules
{

	public class NameCannotBeEmptyRule : IRule
	{
		string name;
		
		
		public NameCannotBeEmptyRule(string name)
		{
			this.name = name;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(name);
		
		public string Message => "Name cannot be empty.";
	}
}

