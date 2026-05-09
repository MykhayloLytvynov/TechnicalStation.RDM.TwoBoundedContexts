using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Location
{
	public class CreateLocationDomainEventHandler : NotifyDomainEventHandler<CreateLocationDomainEvent>
	{
		public CreateLocationDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.CreateLocation)
		{
		}
	}
}

