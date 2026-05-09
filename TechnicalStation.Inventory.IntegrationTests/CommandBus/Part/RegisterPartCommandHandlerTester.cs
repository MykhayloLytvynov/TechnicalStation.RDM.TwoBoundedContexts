using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.Part.Register;
using TechnicalStation.Inventory.Application.Commands.Part.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Part
{
    public class RegisterPartCommandHandlerTester : CommandHandlerTesterBase<RegisterPartCommand>
    {
        [Test]
        public async Task Handle()
        {
            var result = await this.Run();
            this.CheckNotifications(1);
            await this.RunCompensation(result.Id);
        }

        public async Task RunCompensation(int partId)
        {
            var compensationCommand = this.BuildCompensationCommand(partId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterPartCommandResult> Run()
        {
            var command = this.BuildCommand();
            var result = await TestingContext.commandBus.DispatchAsync<RegisterPartCommand, RegisterPartCommandResult>(command);
            return result;
        }

        public RegisterPartCommand BuildCommand()
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterPartCommand(connectionInfo,
                $"SKU-{Guid.NewGuid().ToString("N").Substring(0, 8)}", // Unique SKU
                "Brake Pad Set",
                "High performance ceramic brake pads for sedans",
                "Brembo",
                "Brakes",
                5,   // ReorderThreshold
                20,  // OptimalStockLevel
                true);

            return command;
        }

        public RemovePartCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemovePartCommand(connectionInfo, id);

            return command;
        }
    }
}
