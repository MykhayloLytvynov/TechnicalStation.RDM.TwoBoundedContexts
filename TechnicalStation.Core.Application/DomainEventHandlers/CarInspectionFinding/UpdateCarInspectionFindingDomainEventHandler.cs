using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionFinding
{
	public class UpdateCarInspectionFindingDomainEventHandler : NotifyDomainEventHandler<UpdateCarInspectionFindingDomainEvent>
	{
		public UpdateCarInspectionFindingDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateCarInspectionFinding)
		{
		}
	}
}

