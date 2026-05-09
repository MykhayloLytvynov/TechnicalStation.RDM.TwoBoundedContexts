using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Register
{
	public class RegisterSupplyCommand : CommandBase
	{
		public int SupplierId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		public string InvoiceNumber { get; }
		
		
		public RegisterSupplyCommand(ConnectionInfo connectionInfo, int supplierId, DateTime scheduledDeliveryDate, string invoiceNumber)
		: base(connectionInfo)
		{
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			this.InvoiceNumber = invoiceNumber;
			
		}
	}
}

