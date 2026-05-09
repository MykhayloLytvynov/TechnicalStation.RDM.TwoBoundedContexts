using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Base;
using TechnicalStation.Inventory.Application.Notification;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.DomainEventHandlers.Supplier
{
	public class UpdateSupplierWebsiteDomainEventHandler : NotifyDomainEventHandler<UpdateSupplierWebsiteDomainEvent>
	{
		public UpdateSupplierWebsiteDomainEventHandler(INotificationService notificationService) :
			base(notificationService, NotificationType.UpdateSupplierWebsite)
		{
		}
	}
}

