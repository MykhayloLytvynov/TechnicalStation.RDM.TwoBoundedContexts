using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supplier.Rules
{

	public class EmailCannotBeEmptyRule : IRule
	{
		string email;
		
		
		public EmailCannotBeEmptyRule(string email)
		{
			this.email = email;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(email);
		
		public string Message => "Email cannot be empty.";
	}
}

