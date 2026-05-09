using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Part
{
	public class CreatePartDomainEventHandler : NotifyDomainEventHandler<CreatePartDomainEvent>
	{
		public CreatePartDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.CreatePart)
		{
		}
	}
}

