using Common.Application;
using Common.Application.Bus;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Notification;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.LinkToWork;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.MarkAsFailed;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Modify;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Register;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Remove;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Reverse;
using TechnicalStation.Inventory.Application.Commands.Location.Activate;
using TechnicalStation.Inventory.Application.Commands.Location.Deactivate;
using TechnicalStation.Inventory.Application.Commands.Location.Modify;
using TechnicalStation.Inventory.Application.Commands.Location.Register;
using TechnicalStation.Inventory.Application.Commands.Location.Remove;
using TechnicalStation.Inventory.Application.Commands.Part.Activate;
using TechnicalStation.Inventory.Application.Commands.Part.Deactivate;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Commands.Part.ModifyOptimalStockLevel;
using TechnicalStation.Inventory.Application.Commands.Part.ModifyReorderThreshold;
using TechnicalStation.Inventory.Application.Commands.Part.ModifySku;
using TechnicalStation.Inventory.Application.Commands.Part.Register;
using TechnicalStation.Inventory.Application.Commands.Part.Remove;
using TechnicalStation.Inventory.Application.Commands.StockLevel.ConsumeReserved;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Register;
using TechnicalStation.Inventory.Application.Commands.StockLevel.ReleaseReservation;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Remove;
using TechnicalStation.Inventory.Application.Commands.StockLevel.ReserveStock;
using TechnicalStation.Inventory.Application.Commands.Supplier.Modify;
using TechnicalStation.Inventory.Application.Commands.Supplier.Register;
using TechnicalStation.Inventory.Application.Commands.Supplier.Remove;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Commands.Supply.Register;
using TechnicalStation.Inventory.Application.Commands.Supply.Remove;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Modify;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Register;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Remove;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Application.DomainEventHandlers;

namespace TechnicalStation.Inventory.Application.Commands
{
    public class CommandBusConfigurator
    {
        public ICommandBus commandBus;
        //IDatabaseContextFactory databaseContextFactory;
        //IRepositoryFactory repositoryFactory;
        private EventHandlersSubscriptionConfigurator configurator;
        private INotificationService notificationService;

        public CommandBusConfigurator(IRepositoryFactory repositoryFactory, INotificationService notificationService, ICommandBus commandBus)
        {                   
            ConfigureHandlers(notificationService);

            ILocationRepository locationRepository = repositoryFactory.Create<ILocationRepository>();
            ISupplierRepository supplierRepository = repositoryFactory.Create<ISupplierRepository>();
            ISupplyRepository supplyRepository = repositoryFactory.Create<ISupplyRepository>();
            ISupplyItemRepository supplyItemRepository = repositoryFactory.Create<ISupplyItemRepository>();
            IPartRepository partRepository = repositoryFactory.Create<IPartRepository>();
            IStockLevelRepository stockLevelRepository = repositoryFactory.Create<IStockLevelRepository>();
            IInventoryTransactionRepository inventoryTransactionRepository = repositoryFactory.Create<IInventoryTransactionRepository>();

            commandBus.Register(new RegisterLocationCommandHandler(locationRepository));
            commandBus.Register(new RemoveLocationCommandHandler(locationRepository));
            commandBus.Register(new ModifyLocationCommandHandler(locationRepository));
            commandBus.Register(new ActivateLocationCommandHandler(locationRepository));
            commandBus.Register(new DeactivateLocationCommandHandler(locationRepository));
            
            commandBus.Register(new RegisterSupplierCommandHandler(supplierRepository));
            commandBus.Register(new RemoveSupplierCommandHandler(supplierRepository));
            commandBus.Register(new ModifySupplierCommandHandler(supplierRepository));

            commandBus.Register(new RegisterPartCommandHandler(partRepository));
            commandBus.Register(new RemovePartCommandHandler(partRepository));
            commandBus.Register(new ModifyPartCommandHandler(partRepository));
            commandBus.Register(new ActivatePartCommandHandler(partRepository));
            commandBus.Register(new DeactivatePartCommandHandler(partRepository));
            commandBus.Register(new ModifyPartOptimalStockLevelCommandHandler(partRepository));
            commandBus.Register(new ModifyPartReorderThresholdCommandHandler(partRepository));
            commandBus.Register(new ModifyPartSkuCommandHandler(partRepository));

            commandBus.Register(new RegisterSupplyCommandHandler(supplyRepository, supplierRepository));
            commandBus.Register(new RemoveSupplyCommandHandler(supplyRepository));
            commandBus.Register(new ModifySupplyCommandHandler(supplyRepository, supplierRepository));

            commandBus.Register(new RegisterSupplyItemCommandHandler(supplyRepository, supplyItemRepository, partRepository));
            commandBus.Register(new ModifySupplyItemCommandHandler(supplyRepository, supplyItemRepository, partRepository));
            commandBus.Register(new RemoveSupplyItemCommandHandler(supplyRepository, supplyItemRepository, partRepository));

            commandBus.Register(new RegisterStockLevelCommandHandler(stockLevelRepository, partRepository, supplyItemRepository, locationRepository));
            commandBus.Register(new RemoveStockLevelCommandHandler(stockLevelRepository));
            commandBus.Register(new ReserveStockCommandHandler(stockLevelRepository, partRepository, supplyItemRepository, locationRepository));
            commandBus.Register(new ConsumeReservedCommandHandler(stockLevelRepository, partRepository, supplyItemRepository, locationRepository));
            commandBus.Register(new ReleaseReservationCommandHandler(stockLevelRepository, partRepository, supplyItemRepository, locationRepository));

            commandBus.Register(new RegisterInventoryTransactionCommandHandler(inventoryTransactionRepository, stockLevelRepository));
            commandBus.Register(new ModifyInventoryTransactionCommandHandler(inventoryTransactionRepository, stockLevelRepository));
            commandBus.Register(new MarkAsFailedInventoryTransactionCommandHandler(inventoryTransactionRepository, stockLevelRepository));
            commandBus.Register(new LinkToWorkInventoryTransactionCommandHandler(inventoryTransactionRepository, stockLevelRepository));
            commandBus.Register(new ReverseInventoryTransactionCommandHandler(inventoryTransactionRepository, stockLevelRepository));
            commandBus.Register(new RemoveInventoryTransactionCommandHandler(inventoryTransactionRepository));
        }

        private void ConfigureHandlers(INotificationService notificationService)
        {
            if (configurator == null)
            {
                configurator = new EventHandlersSubscriptionConfigurator();
                configurator.Configure(notificationService);
            }
        }
    }
}
