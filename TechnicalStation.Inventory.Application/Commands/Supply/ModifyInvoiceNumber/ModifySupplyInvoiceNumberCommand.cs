using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ModifyInvoiceNumber
{
	public class ModifySupplyInvoiceNumberCommand : CommandBase
	{
		public int SupplyId { get; }
		public string InvoiceNumber { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifySupplyInvoiceNumberCommand(ConnectionInfo connectionInfo, int supplyId, string invoiceNumber, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			this.InvoiceNumber = invoiceNumber;
			this.ModifyTime = modifyTime;
			
		}
	}
}

