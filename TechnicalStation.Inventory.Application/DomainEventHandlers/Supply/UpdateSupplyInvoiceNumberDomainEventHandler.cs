using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class UpdateSupplyInvoiceNumberDomainEventHandler : NotifyDomainEventHandler<UpdateSupplyInvoiceNumberDomainEvent>
	{
		public UpdateSupplyInvoiceNumberDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateSupplyInvoiceNumber)
		{
		}
	}
}

