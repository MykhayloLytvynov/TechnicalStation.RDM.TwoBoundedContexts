using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspection
{
	public class UpdateCarInspectionDomainEventHandler : NotifyDomainEventHandler<UpdateCarInspectionDomainEvent>
	{
		public UpdateCarInspectionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateCarInspection)
		{
		}
	}
}

