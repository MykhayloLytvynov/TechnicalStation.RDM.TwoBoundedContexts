using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supplier.Rules
{

	public class PhoneNumberCannotBeEmptyRule : IRule
	{
		string phone;
		
		
		public PhoneNumberCannotBeEmptyRule(string phone)
		{
			this.phone = phone;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(phone);
		
		public string Message => "Phone number cannot be empty.";
	}
}

