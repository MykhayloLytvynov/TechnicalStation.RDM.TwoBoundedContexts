using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Part
{
	public class DeletePartDomainEventHandler : NotifyDomainEventHandler<DeletePartDomainEvent>
	{
		public DeletePartDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeletePart)
		{
		}
	}
}

