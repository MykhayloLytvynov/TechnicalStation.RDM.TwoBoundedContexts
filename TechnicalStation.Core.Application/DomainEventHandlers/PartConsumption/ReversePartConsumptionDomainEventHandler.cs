using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartConsumption
{
	public class ReversePartConsumptionDomainEventHandler : NotifyDomainEventHandler<ReversePartConsumptionDomainEvent>
	{
		public ReversePartConsumptionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ReversePartConsumption)
		{
		}
	}
}

