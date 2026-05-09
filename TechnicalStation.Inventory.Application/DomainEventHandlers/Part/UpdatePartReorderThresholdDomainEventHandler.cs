using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Part
{
	public class UpdatePartReorderThresholdDomainEventHandler : NotifyDomainEventHandler<UpdatePartReorderThresholdDomainEvent>
	{
		public UpdatePartReorderThresholdDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdatePartReorderThreshold)
		{
		}
	}
}

