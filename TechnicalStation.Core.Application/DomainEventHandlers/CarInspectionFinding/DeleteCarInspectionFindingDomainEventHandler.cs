using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionFinding
{
	public class DeleteCarInspectionFindingDomainEventHandler : NotifyDomainEventHandler<DeleteCarInspectionFindingDomainEvent>
	{
		public DeleteCarInspectionFindingDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeleteCarInspectionFinding)
		{
		}
	}
}

