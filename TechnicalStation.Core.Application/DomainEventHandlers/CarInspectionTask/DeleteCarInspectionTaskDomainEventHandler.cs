using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionTask
{
	public class DeleteCarInspectionTaskDomainEventHandler : NotifyDomainEventHandler<DeleteCarInspectionTaskDomainEvent>
	{
		public DeleteCarInspectionTaskDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeleteCarInspectionTask)
		{
		}
	}
}

