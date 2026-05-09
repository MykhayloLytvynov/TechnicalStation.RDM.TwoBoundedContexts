using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class UpdateSupplyDomainEventHandler : NotifyDomainEventHandler<UpdateSupplyDomainEvent>
	{
		public UpdateSupplyDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateSupply)
		{
		}
	}
}

