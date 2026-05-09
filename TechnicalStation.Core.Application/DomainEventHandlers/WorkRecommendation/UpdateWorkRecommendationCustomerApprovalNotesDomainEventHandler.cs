using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.DomainEventHandlers.Base;
using TechnicalStation.Core.Application.Notification;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.DomainEventHandlers.WorkRecommendation
{
	public class UpdateWorkRecommendationCustomerApprovalNotesDomainEventHandler : NotifyDomainEventHandler<UpdateWorkRecommendationCustomerApprovalNotesDomainEvent>
	{
		public UpdateWorkRecommendationCustomerApprovalNotesDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateWorkRecommendationCustomerApprovalNotes)
		{
		}
	}
}

