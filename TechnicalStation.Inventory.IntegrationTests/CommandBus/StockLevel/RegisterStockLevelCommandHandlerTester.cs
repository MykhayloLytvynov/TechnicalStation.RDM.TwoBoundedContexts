using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Register;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Location;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    public class RegisterStockLevelCommandHandlerTester : CommandHandlerTesterBase<RegisterStockLevelCommand>
    {
        private RegisterSupplyItemCommandHandlerTester registerSupplyItemCommandHandlerTester = new RegisterSupplyItemCommandHandlerTester();
        private RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();
        private RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();
        private RegisterLocationCommandHandlerTester registerLocationCommandHandlerTester = new RegisterLocationCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerSupplierCommandHandlerTester = this.registerSupplyCommandHandlerTester.registerSupplierCommandHandlerTester;

            var registerSupplierCommandResult = await registerSupplierCommandHandlerTester.Run();
            int supplierId = registerSupplierCommandResult.Id;
            this.CheckNotifications(1);

            var registerSupplyCommandResult = await this.registerSupplyCommandHandlerTester.Run(supplierId);
            int supplyId = registerSupplyCommandResult.Id;
            this.CheckNotifications(1);

            var registerPartCommandResult = await this.registerPartCommandHandlerTester.Run();
            int partId = registerPartCommandResult.Id;
            this.CheckNotifications(1);

            var registerSupplyItemResult = await this.registerSupplyItemCommandHandlerTester.Run(supplyId, partId);
            int supplyItemId = registerSupplyItemResult.Id;
            int initialQuantity = 100;
            this.CheckNotifications(1);

            var registerLocationCommandResult = await registerLocationCommandHandlerTester.Run();
            int locationId = registerLocationCommandResult.Id;
            this.CheckNotifications(1);

            var result = await this.Run(supplyItemId, partId, locationId, initialQuantity);
            int stockLevelId = result.Id;
            this.CheckNotifications(1);

            await this.RunCompensation(stockLevelId);
            await this.registerLocationCommandHandlerTester.RunCompensation(locationId);
            await this.registerSupplyItemCommandHandlerTester.RunCompensation(supplyItemId, supplyId);
            await registerPartCommandHandlerTester.RunCompensation(partId);
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public async Task RunCompensation(int stockLevelId)
        {
            var compensationCommand = this.BuildCompensationCommand(stockLevelId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterStockLevelCommandResult> Run(int supplyItemId, int partId, int locationId, int initialQuantity)
        {
            var command = this.BuildCommand(supplyItemId, partId, locationId, initialQuantity);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterStockLevelCommand, RegisterStockLevelCommandResult>(command);
            return result;
        }

        private RegisterStockLevelCommand BuildCommand(int supplyItemId, int partId, int locationId, int initialQuantity)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterStockLevelCommand(connectionInfo, partId, supplyItemId, locationId, initialQuantity);

            return command;
        }

        public RemoveStockLevelCommand BuildCompensationCommand(int stockLevelId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveStockLevelCommand(connectionInfo, stockLevelId);

            return command;
        }
    }
}
