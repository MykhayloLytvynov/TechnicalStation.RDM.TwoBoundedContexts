using Common.Application.Contract.Notification;
using Common.Domain.Events;
using TechnicalStation.Inventory.Application.DomainEventHandlers.InventoryTransaction;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Location;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Part;
using TechnicalStation.Inventory.Application.DomainEventHandlers.StockLevel;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Supplier;
using TechnicalStation.Inventory.Application.DomainEventHandlers.Supply;
using TechnicalStation.Inventory.Application.DomainEventHandlers.SupplyItem;


namespace TechnicalStation.Inventory.Application.DomainEventHandlers
{
    public class EventHandlersSubscriptionConfigurator
    {
        public void Configure(INotificationService notificationService)
        {
            DomainEventDispatcher.Instance.Subscribe(new ActivatePartDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CreatePartDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeactivatePartDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeletePartDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartOptimalStockLevelDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartReorderThresholdDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdatePartSkuDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateSupplierDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteSupplierDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplierAddressDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplierDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplierEmailDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplierPhoneNumberDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplierWebsiteDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CancelSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CreateSupplyDomainEventHandler(notificationService));

            // Car inspection
            DomainEventDispatcher.Instance.Subscribe(new DeleteSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new PartiallyReceiveSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReceiveSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ScheduleSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplyDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplyInvoiceNumberDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateSupplyItemDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteSupplyItemDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReceiveSupplyItemQuantityDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateSupplyItemDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new ActivateLocationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeactivateLocationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CreateLocationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateLocationCodeDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateLocationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteLocationDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new ConsumeReservedDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new CreateStockLevelDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteStockLevelDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new IncreaseStockDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DecreaseStockDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReserveStockDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new TransferStockDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReleaseReservationDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateStockLevelDomainEventHandler(notificationService));

            DomainEventDispatcher.Instance.Subscribe(new CreateInventoryTransactionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new DeleteInventoryTransactionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new LinkToWorkInventoryTransactionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new MarkAsFailedInventoryTransactionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new ReverseInventoryTransactionDomainEventHandler(notificationService));
            DomainEventDispatcher.Instance.Subscribe(new UpdateInventoryTransactionDomainEventHandler(notificationService));
        }
    }
}
