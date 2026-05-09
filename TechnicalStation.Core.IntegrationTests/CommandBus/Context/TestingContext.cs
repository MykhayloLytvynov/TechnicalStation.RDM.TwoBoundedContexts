using Common.Application.Bus;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Notification;
using Common.Application.Dal;
using Common.Application.Extensions;
using TechnicalStation.Core.Application.DomainEventHandlers;
using TechnicalStation.Core.Infrastructure.Dal;
using TechnicalStation.Core.Infrastructure.Dal.MySql;
using Common.Application;
using TechnicalStation.Core.Application.Commands;
using TechnicalStation.Core.Application.Contract.Inventory;
using TechnicalStation.Core.Infrastructure.Inventory.TechnicalStation.Core.Infrastructure.Inventory;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Context
{
    public static class TestingContext
    {
        public static ICommandBus commandBus;

        private static EventHandlersSubscriptionConfigurator configurator;
        private static NotificationService notificationService;

        static TestingContext()
        {
            string connectionString =
                ConnectionStringReader.GetConnectionString(databaseName: "ts", xmlFilePath: "Configuration/connectionStrings.config");

            IInventoryServiceClient inventoryServiceClient = new InventoryServiceClientStub();
            IDatabaseContextFactory databaseContextFactory = new DatabaseContextFactory(connectionString);
            IRepositoryFactory repositoryFactory = new RepositoryFactory(databaseContextFactory);
            notificationService = new NotificationService();
            //ConfigureHandlers(notificationService);
            commandBus = new Common.Application.Bus.CommandBus();

            CommandBusConfigurator commandBusConfigurator =
                new CommandBusConfigurator(inventoryServiceClient, repositoryFactory, notificationService, commandBus);

        }

        private static void ConfigureHandlers(INotificationService notificationService)
        {
            if (configurator == null)
            {
                configurator = new EventHandlersSubscriptionConfigurator();
                configurator.Configure(notificationService);
            }
        }

        public static List<string> GetNotifications()
        {
            List<string> result = notificationService.NotificationCollection.GetItems();

            return result;
        }

        public static void ClearNotifications()
        {
            notificationService.NotificationCollection.Clear();
        }
    }
}
