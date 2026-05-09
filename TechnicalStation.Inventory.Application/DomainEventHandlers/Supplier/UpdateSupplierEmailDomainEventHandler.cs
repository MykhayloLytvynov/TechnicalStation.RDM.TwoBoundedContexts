using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supplier
{
	public class UpdateSupplierEmailDomainEventHandler : NotifyDomainEventHandler<UpdateSupplierEmailDomainEvent>
	{
		public UpdateSupplierEmailDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateSupplierEmail)
		{
		}
	}
}

