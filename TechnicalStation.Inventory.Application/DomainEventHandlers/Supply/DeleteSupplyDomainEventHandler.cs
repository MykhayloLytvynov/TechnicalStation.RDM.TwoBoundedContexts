using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class DeleteSupplyDomainEventHandler : NotifyDomainEventHandler<DeleteSupplyDomainEvent>
	{
		public DeleteSupplyDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeleteSupply)
		{
		}
	}
}

