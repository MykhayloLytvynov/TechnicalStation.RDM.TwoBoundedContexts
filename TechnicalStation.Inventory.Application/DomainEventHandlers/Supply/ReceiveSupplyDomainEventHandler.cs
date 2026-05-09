using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class ReceiveSupplyDomainEventHandler : NotifyDomainEventHandler<ReceiveSupplyDomainEvent>
	{
		public ReceiveSupplyDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ReceiveSupply)
		{
		}
	}
}

