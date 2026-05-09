using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.DomainEventHandlers.WorkRecommendation
{
	public class ConvertWorkRecommendationToWorkDomainEventHandler : NotifyDomainEventHandler<ConvertWorkRecommendationToWorkDomainEvent>
	{
		public ConvertWorkRecommendationToWorkDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.ConvertWorkRecommendationToWork)
		{
		}
	}
}

