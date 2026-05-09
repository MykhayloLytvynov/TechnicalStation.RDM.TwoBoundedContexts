using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.Supply.Register;
using TechnicalStation.Inventory.Application.Commands.Supply.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply
{
    public class RegisterSupplyCommandHandlerTester : CommandHandlerTesterBase<RegisterSupplyCommand>
    {
        public RegisterSupplierCommandHandlerTester registerSupplierCommandHandlerTester = new RegisterSupplierCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerSupplierCommandResult = await this.registerSupplierCommandHandlerTester.Run();
            int supplierId = registerSupplierCommandResult.Id;
            this.CheckNotifications(1);

            var result = await this.Run(supplierId);
            this.CheckNotifications(1);

            await this.RunCompensation(result.Id);

            await this.registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public async Task RunCompensation(int supplyId)
        {
            var compensationCommand = this.BuildCompensationCommand(supplyId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterSupplyCommandResult> Run(int supplierId)
        {
            var command = this.BuildCommand(supplierId);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterSupplyCommand, RegisterSupplyCommandResult>(command);
            return result;
        }

        private RegisterSupplyCommand BuildCommand(int supplierId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterSupplyCommand(connectionInfo,
                supplierId, DateTime.Now.AddDays(2), "1234567");

            return command;
        }

        public RemoveSupplyCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveSupplyCommand(connectionInfo, id);

            return command;
        }
    }
}
