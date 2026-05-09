using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.SupplyItem
{
	public class ReceiveSupplyItemQuantityDomainEventHandler : NotifyDomainEventHandler<ReceiveSupplyItemQuantityDomainEvent>
	{
		public ReceiveSupplyItemQuantityDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ReceiveSupplyItemQuantity)
		{
		}
	}
}

