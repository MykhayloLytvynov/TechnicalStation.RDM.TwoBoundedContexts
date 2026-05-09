using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.InventoryTransaction
{
	public class UpdateInventoryTransactionDomainEventHandler : NotifyDomainEventHandler<UpdateInventoryTransactionDomainEvent>
	{
		public UpdateInventoryTransactionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateInventoryTransaction)
		{
		}
	}
}

