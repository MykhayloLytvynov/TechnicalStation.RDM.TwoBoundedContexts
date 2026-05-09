using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartConsumption
{
	public class ConfirmPartConsumptionDomainEventHandler : NotifyDomainEventHandler<ConfirmPartConsumptionDomainEvent>
	{
		public ConfirmPartConsumptionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ConfirmPartConsumption)
		{
		}
	}
}

