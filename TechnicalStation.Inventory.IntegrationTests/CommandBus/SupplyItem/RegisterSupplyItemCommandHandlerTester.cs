using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Register;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem
{
    public class RegisterSupplyItemCommandHandlerTester : CommandHandlerTesterBase<RegisterSupplyItemCommand>
    {
        private RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();
        private RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();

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

            var result = await this.Run(supplyId, partId);
            this.CheckNotifications(1);

            await this.RunCompensation(result.Id, supplyId);
            await registerPartCommandHandlerTester.RunCompensation(partId);
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public async Task RunCompensation(int supplyItemId, int supplyId)
        {
            var compensationCommand = this.BuildCompensationCommand(supplyItemId, supplyId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterSupplyItemCommandResult> Run(int supplyId, int partId)
        {
            var command = this.BuildCommand(supplyId, partId);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterSupplyItemCommand, RegisterSupplyItemCommandResult>(command);
            return result;
        }

        private RegisterSupplyItemCommand BuildCommand(int supplyId, int partId)
        {
            var connectionInfo = this.GetConnectionInfo();
            
            var command = new RegisterSupplyItemCommand(connectionInfo,
                supplyId, 
                partId, 
                100, // Quantity
                25.99m, // UnitCost
                39.99m, // SellingPrice
                $"BATCH-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                DateTime.UtcNow.AddMonths(-1), // Manufactured 1 month ago
                DateTime.UtcNow.AddYears(2));

            return command;
        }

        public RemoveSupplyItemCommand BuildCompensationCommand(int id, int supplyId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveSupplyItemCommand(connectionInfo, id, supplyId);

            return command;
        }
    }
}
