using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartReservation
{
	public class ReleasePartReservationDomainEventHandler : NotifyDomainEventHandler<ReleasePartReservationDomainEvent>
	{
		public ReleasePartReservationDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ReleasePartReservation)
		{
		}
	}
}

