using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartConsumption
{
	public class DeletePartConsumptionDomainEventHandler : NotifyDomainEventHandler<DeletePartConsumptionDomainEvent>
	{
		public DeletePartConsumptionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.DeletePartConsumption)
		{
		}
	}
}

