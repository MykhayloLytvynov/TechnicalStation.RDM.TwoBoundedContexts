using System;
using Common.Domain.Rules;

namespace TechnicalStation.Inventory.Domain.Supply.Rules
{

	public class InvoiceNumberCannotBeEmptyRule : IRule
	{
		string invoiceNumber;
		
		
		public InvoiceNumberCannotBeEmptyRule(string invoiceNumber)
		{
			this.invoiceNumber = invoiceNumber;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(invoiceNumber);
		
		public string Message => "Invoice number cannot be empty.";
	}
}

