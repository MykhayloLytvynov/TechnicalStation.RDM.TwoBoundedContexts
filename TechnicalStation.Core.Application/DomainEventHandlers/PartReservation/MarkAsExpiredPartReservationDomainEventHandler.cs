using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartReservation
{
	public class MarkAsExpiredPartReservationDomainEventHandler : NotifyDomainEventHandler<MarkAsExpiredPartReservationDomainEvent>
	{
		public MarkAsExpiredPartReservationDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.MarkAsExpiredPartReservation)
		{
		}
	}
}

