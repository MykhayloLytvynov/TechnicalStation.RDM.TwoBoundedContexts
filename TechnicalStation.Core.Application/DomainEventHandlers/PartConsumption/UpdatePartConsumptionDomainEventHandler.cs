using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.DomainEventHandlers.PartConsumption
{
	public class UpdatePartConsumptionDomainEventHandler : NotifyDomainEventHandler<UpdatePartConsumptionDomainEvent>
	{
		public UpdatePartConsumptionDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdatePartConsumption)
		{
		}
	}
}

