using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Location
{
	public class DeactivateLocationDomainEventHandler : NotifyDomainEventHandler<DeactivateLocationDomainEvent>
	{
		public DeactivateLocationDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeactivateLocation)
		{
		}
	}
}

