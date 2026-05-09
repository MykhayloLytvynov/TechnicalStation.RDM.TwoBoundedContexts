using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Part
{
	public class UpdatePartOptimalStockLevelDomainEventHandler : NotifyDomainEventHandler<UpdatePartOptimalStockLevelDomainEvent>
	{
		public UpdatePartOptimalStockLevelDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdatePartOptimalStockLevel)
		{
		}
	}
}

