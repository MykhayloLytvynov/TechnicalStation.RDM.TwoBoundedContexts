using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionFinding
{
	public class CreateCarInspectionFindingDomainEventHandler : NotifyDomainEventHandler<CreateCarInspectionFindingDomainEvent>
	{
		public CreateCarInspectionFindingDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.CreateCarInspectionFinding)
		{
		}
	}
}

