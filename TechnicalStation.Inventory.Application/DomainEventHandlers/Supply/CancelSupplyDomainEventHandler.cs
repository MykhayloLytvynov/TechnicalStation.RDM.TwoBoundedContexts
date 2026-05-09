using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class CancelSupplyDomainEventHandler : NotifyDomainEventHandler<CancelSupplyDomainEvent>
	{
		public CancelSupplyDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.CancelSupply)
		{
		}
	}
}

