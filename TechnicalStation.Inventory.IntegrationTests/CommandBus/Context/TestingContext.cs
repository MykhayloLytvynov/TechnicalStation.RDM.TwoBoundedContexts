using Common.Application.Bus;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Notification;
using Common.Application.Dal;
using Common.Application.Extensions;
using TechnicalStation.Inventory.Application.DomainEventHandlers;
using TechnicalStation.Inventory.Infrastructure.Dal;
using TechnicalStation.Inventory.Infrastructure.Dal.MySql;
using Common.Application;
using TechnicalStation.Inventory.Application.Commands;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Context
{
    public static class TestingContext
    {
        public static ICommandBus commandBus;

        private static EventHandlersSubscriptionConfigurator configurator;
        private static NotificationService notificationService;
        private static IRepositoryFactory repositoryFactory;

        static TestingContext()
        {
            string connectionString =
                ConnectionStringReader.GetConnectionString(databaseName: "ts", xmlFilePath: "Configuration/connectionStrings.config");

            IDatabaseContextFactory databaseContextFactory = new DatabaseContextFactory(connectionString);
            repositoryFactory = new RepositoryFactory(databaseContextFactory);
            notificationService = new NotificationService();

            commandBus = new Common.Application.Bus.CommandBus();

            CommandBusConfigurator commandBusConfigurator =
                new CommandBusConfigurator(repositoryFactory, notificationService, commandBus);
        }

        public static List<string> GetNotifications()
        {
            List<string> result = notificationService.NotificationCollection.GetItems();

            return result;
        }

        public static List<NotificationInfo> GetNotificationInfos()
        {
            List<NotificationInfo> result = notificationService.NotificationInfoCollection.GetItems();

            return result;
        }

        public static void ClearNotifications()
        {
            notificationService.NotificationCollection.Clear();
        }

        public static async Task ClearDataAsync()
        {
            await repositoryFactory.ClearDataAsync();
        }
    }
}
