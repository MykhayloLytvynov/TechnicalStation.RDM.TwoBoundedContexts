using Common.Application.Contract.Notification;
using Common.Domain.Events;
using TechnicalStation.Core.Application.DomainEventHandlers.Car;
using TechnicalStation.Core.Application.DomainEventHandlers.CarInspection;
using TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionFinding;
using TechnicalStation.Core.Application.DomainEventHandlers.CarInspectionTask;
using TechnicalStation.Core.Application.DomainEventHandlers.Customer;
using TechnicalStation.Core.Application.DomainEventHandlers.Order;
using TechnicalStation.Core.Application.DomainEventHandlers.PartConsumption;
using TechnicalStation.Core.Application.DomainEventHandlers.PartReservation;
using TechnicalStation.Core.Application.DomainEventHandlers.User;
using TechnicalStation.Core.Application.DomainEventHandlers.Work;
using TechnicalStation.Core.Application.DomainEventHandlers.Worker;
using TechnicalStation.Core.Application.DomainEventHandlers.WorkRecommendation;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.DomainEventHandlers
{
    public class EventHandlersSubscriptionConfigurator
    {
        public void Configure(INotificationService notificationService)
        {
            DomainEventDispatcher.Instance.Subscribe(new CarAddedThenNotifyCarEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CarUpdatedThenNotifyCarEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CarDeletedThenNotifyCarEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CustomerAddedThenNotifyCustomerEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CustomerUpdatedThenNotifyCustomerEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CustomerDeletedThenNotifyCustomerEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new OrderAddedThenNotifyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new OrderUpdatedThenNotifyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new OrderDeletedThenNotifyDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new WorkDeletedThenNotifyWorkEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new WorkUpdatedThenNotifyWorkEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new WorkAddedThenNotifyWorkEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new WorkerDeletedThenNotifyWorkerEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new WorkerUpdatedThenNotifyWorkerEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new WorkerAddedThenNotifyWorkerEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new PasswordChangedThenNotifyUserEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UserEnteredTheSystemThenSubscribeUserToNotificationsHandler(notificationService));

            // Car inspection
            DomainEventDispatcher.Instance.Subscribe(new CreateCarInspectionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteCarInspectionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionIssueDescriptionDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateCarInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteCarInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new StartInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new FinishInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ScheduleInspectionTaskDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionTaskRequiredExpertiseDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionTaskWorkerIdDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateCarInspectionFindingDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteCarInspectionFindingDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateCarInspectionFindingDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateWorkRecommendationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteWorkRecommendationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateWorkRecommendationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ApproveWorkRecommendationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new RejectWorkRecommendationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ConvertWorkRecommendationToWorkDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateWorkRecommendationCustomerApprovalNotesDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CompleteWorkOnWorkRecommendationDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreatePartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new AssignToWorkPartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeletePartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ConsumePartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReleasePartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new MarkAsExpiredPartReservationDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreatePartConsumptionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartConsumptionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeletePartConsumptionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ConfirmPartConsumptionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReversePartConsumptionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new MarkAsFailedPartConsumptionDomainEventHandler(notificationService));
        }
    }
}
