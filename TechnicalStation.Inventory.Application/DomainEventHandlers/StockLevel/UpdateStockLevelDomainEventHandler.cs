using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.StockLevel
{
	public class UpdateStockLevelDomainEventHandler : NotifyDomainEventHandler<UpdateStockLevelDomainEvent>
	{
		public UpdateStockLevelDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateStockLevel)
		{
		}
	}
}

