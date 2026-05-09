using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Register;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Remove;
using TechnicalStation.Inventory.Domain.InventoryTransaction;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Location;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.InventoryTransaction
{
    public class RegisterInventoryTransactionCommandHandlerTester : CommandHandlerTesterBase<RegisterInventoryTransactionCommand>
    {
        private RegisterSupplyItemCommandHandlerTester registerSupplyItemCommandHandlerTester = new RegisterSupplyItemCommandHandlerTester();

        private RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();

        private RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();

        private RegisterLocationCommandHandlerTester registerLocationCommandHandlerTester = new RegisterLocationCommandHandlerTester();

        private RegisterStockLevelCommandHandlerTester registerStockLevelCommandHandlerTester = new RegisterStockLevelCommandHandlerTester();
        
        [Test]
        public async Task Handle()
        {
            var registerSupplierCommandHandlerTester =
                this.registerSupplyCommandHandlerTester.registerSupplierCommandHandlerTester;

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

            var registerStockLevelCommandResult = await this.registerStockLevelCommandHandlerTester.Run(supplyItemId, partId, locationId, initialQuantity);
            int stockLevelId = registerStockLevelCommandResult.Id;
            this.CheckNotifications(1);

            int quantity = 10;
            var transactionType = InventoryTransactionType.Consumption;
            int reversedTransactionId = 0;
            int workId = 1;
            DateTime transactionDate = DateTime.Now;
            decimal unitCost = 100m;
            int workerId = 10;
            string notes = "Notes";

            var result = await this.Run(transactionType, reversedTransactionId, stockLevelId, quantity, workId, transactionDate, unitCost, notes, workerId);
            int inventoryTransactionId = result.Id;
            this.CheckNotifications(1);

            await this.RunAfterRegister(inventoryTransactionId, reversedTransactionId, result.ModifyTime);

            await this.RunCompensation(inventoryTransactionId);

            await this.registerStockLevelCommandHandlerTester.RunCompensation(stockLevelId);
            await this.registerLocationCommandHandlerTester.RunCompensation(locationId);
            await this.registerSupplyItemCommandHandlerTester.RunCompensation(supplyItemId, supplyId);
            await registerPartCommandHandlerTester.RunCompensation(partId);
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        protected virtual async Task RunAfterRegister(int inventoryTransactionId, int reversedTransactionId, DateTime timeStamp)
        {
        }

        public async Task RunCompensation(int inventoryTransactionId)
        {
            var compensationCommand = this.BuildCompensationCommand(inventoryTransactionId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterInventoryTransactionCommandResult> Run(InventoryTransactionType transactionType, int reversedTransactionId, int stockLevelId, int quantity, int workId, DateTime transactionDate, decimal unitCost, string notes, int workerId)
        {
            var command = this.BuildCommand(transactionType, reversedTransactionId, stockLevelId, quantity, workId, transactionDate, unitCost, notes, workerId);
            var result = await TestingContext.commandBus
                .DispatchAsync<RegisterInventoryTransactionCommand, RegisterInventoryTransactionCommandResult>(command);
            return result;
        }

        private RegisterInventoryTransactionCommand BuildCommand(InventoryTransactionType transactionType, int reversedTransactionId, int stockLevelId, int quantity, int workId, DateTime transactionDate, decimal unitCost, string notes, int workerId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command =
                new RegisterInventoryTransactionCommand(connectionInfo, transactionType, reversedTransactionId, stockLevelId, quantity, workId, transactionDate, unitCost, notes, workerId);

            return command;
        }

        public RemoveInventoryTransactionCommand BuildCompensationCommand(int inventoryTransactionId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveInventoryTransactionCommand(connectionInfo, inventoryTransactionId);

            return command;
        }
    }
}
