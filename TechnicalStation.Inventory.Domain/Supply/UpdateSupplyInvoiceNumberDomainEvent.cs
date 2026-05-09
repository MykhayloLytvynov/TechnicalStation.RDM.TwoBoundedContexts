using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supply
{
	public class UpdateSupplyInvoiceNumberDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string InvoiceNumber { get; }
		
		
		public UpdateSupplyInvoiceNumberDomainEvent(int id, DateTime modifyTime, string invoiceNumber)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.InvoiceNumber = invoiceNumber;
			
		}
	}
}

