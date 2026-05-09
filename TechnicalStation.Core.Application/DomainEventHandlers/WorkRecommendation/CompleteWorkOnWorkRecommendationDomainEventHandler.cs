using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.DomainEventHandlers.WorkRecommendation
{
	public class CompleteWorkOnWorkRecommendationDomainEventHandler : NotifyDomainEventHandler<CompleteWorkOnWorkRecommendationDomainEvent>
	{
		public CompleteWorkOnWorkRecommendationDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.CompleteWorkOnWorkRecommendation)
		{
		}
	}
}

