using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supply
{
	public class ScheduleSupplyDomainEventHandler : NotifyDomainEventHandler<ScheduleSupplyDomainEvent>
	{
		public ScheduleSupplyDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ScheduleSupply)
		{
		}
	}
}

