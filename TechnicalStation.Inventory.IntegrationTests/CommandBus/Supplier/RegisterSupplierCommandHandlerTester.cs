    using NUnit.Framework;
    using TechnicalStation.Inventory.Application.Commands.Supplier.Register;
    using TechnicalStation.Inventory.Application.Commands.Supplier.Remove;
    using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
    using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

    namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier
    {
        public class RegisterSupplierCommandHandlerTester : CommandHandlerTesterBase<RegisterSupplierCommand>
        {
            [Test]
            public async Task Handle()
            {
                var result = await this.Run();
                this.CheckNotifications(1);
                await this.RunCompensation(result.Id);
            }

            public async Task RunCompensation(int supplierId)
            {
                var compensationCommand = this.BuildCompensationCommand(supplierId);
                await TestingContext.commandBus.DispatchAsync(compensationCommand);
                this.CheckNotifications(1);
            }

            public async Task<RegisterSupplierCommandResult> Run()
            {
                var command = this.BuildCommand();
                var result = await TestingContext.commandBus.DispatchAsync<RegisterSupplierCommand, RegisterSupplierCommandResult>(command);
                return result;
            }

            public RegisterSupplierCommand BuildCommand()
            {
                var connectionInfo = this.GetConnectionInfo();

                var command = new RegisterSupplierCommand(connectionInfo,
                    "Test Supplier Name",
                    "John Doe",
                    "123 Main St",
                    "+1234567890",
                    "supplier@test.com",
                    "https://supplier.test.com",
                    true);

                return command;
            }

            public RemoveSupplierCommand BuildCompensationCommand(int id)
            {
                var connectionInfo = this.GetConnectionInfo();

                var command = new RemoveSupplierCommand(connectionInfo, id);

                return command;
            }
        }
    }

