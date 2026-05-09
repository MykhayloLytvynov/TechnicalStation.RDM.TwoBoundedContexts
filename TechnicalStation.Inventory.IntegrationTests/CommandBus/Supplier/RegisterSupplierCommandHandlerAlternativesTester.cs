using Common.Domain.Rules;
using Common.Tests.Extensions;
using NUnit.Framework;
using TechnicalStation.Inventory.Application.Commands.Part.Register;
using TechnicalStation.Inventory.Application.Commands.Supplier.Register;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier
{
    public abstract class RegisterSupplierCommandHandlerAlternativesTesterBase : CommandHandlerTesterBase<RegisterSupplierCommand>
    {
        [Test]
        public async Task Handle()
        {
            await this.Run();
        }

        public async Task Run()
        {
            var commands = this.BuildCommands();
            foreach (var command in commands)
            {
                Assert.ThrowsAsync<RuleValidationException>(async () => await TestingContext.commandBus.DispatchAsync<RegisterSupplierCommand, RegisterSupplierCommandResult>(command));
            }
        }

        public abstract List<RegisterSupplierCommand> BuildCommands();

    }

    public class RegisterSupplierCommandHandlerRequiredFieldsTester : RegisterSupplierCommandHandlerAlternativesTesterBase
    {
        public override List<RegisterSupplierCommand> BuildCommands()
        {
            List<RegisterSupplierCommand> commands = new List<RegisterSupplierCommand>();

            var connectionInfo = this.GetConnectionInfo();

            var baseCommand = new RegisterSupplierCommand(connectionInfo,
                "Fabric",
                "John Doe",
                "123 Main St",
                "+1234567890", 
                "supplier@test.com",
                "https://supplier.test.com",
                true);

            commands.Add(baseCommand.DeepCopyX().SetProperty(p => p.Name, "")); // Here I need to change name field to "" - How could I do it?
            //commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.ContactPerson, ""));
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Address, ""));
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.PhoneNumber, ""));
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Email, ""));

            return commands;
        }
    }


}
