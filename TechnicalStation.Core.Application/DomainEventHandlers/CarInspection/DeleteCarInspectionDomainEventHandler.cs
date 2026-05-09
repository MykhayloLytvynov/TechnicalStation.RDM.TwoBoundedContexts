using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspection
{
	public class DeleteCarInspectionDomainEventHandler : NotifyDomainEventHandler<DeleteCarInspectionDomainEvent>
	{
		public DeleteCarInspectionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeleteCarInspection)
		{
		}
	}
}

