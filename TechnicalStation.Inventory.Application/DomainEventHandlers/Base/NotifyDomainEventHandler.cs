using Common.Application.Contract.Notification;
using Common.Application.Events.Domain;
using Common.Domain.Events;
using TechnicalStation.Inventory.Application.Notification;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Base
{
    public class NotifyDomainEventHandler<TEvent> : NotifyDomainEventHandlerBase<TEvent> where TEvent : class, IDomainEvent
    {
        public NotifyDomainEventHandler(INotificationService notificationService, NotificationType notificationType) : base(notificationService, (int)notificationType)
        {
        }
    }
}
