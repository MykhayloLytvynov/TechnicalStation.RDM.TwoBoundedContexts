using System;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ModifyInvoiceNumber
{
	public class ModifySupplyInvoiceNumberCommandResult
	{
		public int SupplyId { get; }
		public DateTime ModifyTime { get; }
		public string InvoiceNumber { get; }
		
		
		public ModifySupplyInvoiceNumberCommandResult(int supplyId, DateTime modifyTime, string invoiceNumber)
		{
			this.SupplyId = supplyId;
			this.ModifyTime = modifyTime;
			this.InvoiceNumber = invoiceNumber;
			
		}
	}
}

