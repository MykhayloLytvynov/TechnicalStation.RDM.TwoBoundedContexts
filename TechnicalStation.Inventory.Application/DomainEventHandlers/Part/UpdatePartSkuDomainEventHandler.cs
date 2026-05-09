using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Part
{
	public class UpdatePartSkuDomainEventHandler : NotifyDomainEventHandler<UpdatePartSkuDomainEvent>
	{
		public UpdatePartSkuDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdatePartSku)
		{
		}
	}
}

