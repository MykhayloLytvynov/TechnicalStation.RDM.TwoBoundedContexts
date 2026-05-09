using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.InventoryTransaction
{
	public class ReverseInventoryTransactionDomainEventHandler : NotifyDomainEventHandler<ReverseInventoryTransactionDomainEvent>
	{
		public ReverseInventoryTransactionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ReverseInventoryTransaction)
		{
		}
	}
}

