using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.InventoryTransaction
{
	public class LinkToWorkInventoryTransactionDomainEventHandler : NotifyDomainEventHandler<LinkToWorkInventoryTransactionDomainEvent>
	{
		public LinkToWorkInventoryTransactionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.LinkToWorkInventoryTransaction)
		{
		}
	}
}

