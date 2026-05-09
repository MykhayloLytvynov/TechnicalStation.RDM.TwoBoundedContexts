using Common.Domain.Rules;
using Common.Tests.Extensions;
using NUnit.Framework;
using System.Data;
using TechnicalStation.Inventory.Application.Commands.Part.Register;
using TechnicalStation.Inventory.Application.Commands.Part.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Part
{
    public abstract class RegisterPartCommandHandlerAlternativesTesterBase : CommandHandlerTesterBase<RegisterPartCommand>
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
                Assert.ThrowsAsync<RuleValidationException>(async () =>
                    await TestingContext.commandBus.DispatchAsync<RegisterPartCommand, RegisterPartCommandResult>(command));
            }
        }

        public abstract List<RegisterPartCommand> BuildCommands();
    }

    // ===== SPECIFIC ALTERNATIVE TESTERS =====

    public class RegisterPartCommandHandlerRequiredFieldsTester : RegisterPartCommandHandlerAlternativesTesterBase
    {
        public override List<RegisterPartCommand> BuildCommands()
        {
            List<RegisterPartCommand> commands = new List<RegisterPartCommand>();
            var connectionInfo = this.GetConnectionInfo();

            // Create a base valid command
            var baseCommand = new RegisterPartCommand(connectionInfo,
                $"SKU-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                "Brake Pad Set",
                "Description",
                "Manufacturer",
                "Category",
                5,
                20,
                true);

            // Test each required field being empty (nrmin = 1 fields)
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Sku, ""));
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Name, ""));
            //commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Description, ""));
            //commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.Category, ""));

            // Manufacturer is optional (nrmin = 0), so no test for empty manufacturer
            // IsActive has default value true

            return commands;
        }


    }

    public class RegisterPartCommandHandlerInvalidStockLevelsTester : RegisterPartCommandHandlerAlternativesTesterBase
    {
        public override List<RegisterPartCommand> BuildCommands()
        {
            List<RegisterPartCommand> commands = new List<RegisterPartCommand>();
            var connectionInfo = this.GetConnectionInfo();

            // Create a base valid command
            var baseCommand = new RegisterPartCommand(connectionInfo,
                $"SKU-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                "Brake Pad Set",
                "Description",
                "Manufacturer",
                "Category",
                5,
                20,
                true);

            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.ReorderThreshold, -5)); // Invalid: negative reorder threshold
            
            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.ReorderThreshold, 10)
                                                .SetProperty(c => c.OptimalStockLevel, 5)); // Invalid: OptimalStockLevel (5) <= ReorderThreshold (10)

            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.ReorderThreshold, 10) // Invalid: OptimalStockLevel (10) <= ReorderThreshold (10)
                                                .SetProperty(c => c.OptimalStockLevel, 10));

            commands.Add(baseCommand.DeepCopyX().SetProperty(c => c.ReorderThreshold, 5) 
                                                .SetProperty(c => c.OptimalStockLevel, 0)); // Zero optimal stock level
           
            return commands;
        }
    }

    public class RegisterPartCommandHandlerDuplicateSkuTester : CommandHandlerTesterBase<RegisterPartCommand>
    {
        [Test]
        public async Task Handle()
        {
            var connectionInfo = this.GetConnectionInfo();
            var sku = $"DUP-SKU-{Guid.NewGuid().ToString("N").Substring(0, 8)}";

            // First registration - should succeed
            var command1 = new RegisterPartCommand(connectionInfo,
                sku,
                "First Part",
                "First Description",
                "Manufacturer A",
                "Category A",
                5,
                20,
                true);

            var result1 = await TestingContext.commandBus.DispatchAsync<RegisterPartCommand, RegisterPartCommandResult>(command1);
            this.CheckNotifications(1);

            // Second registration with same SKU - should throw
            var command2 = new RegisterPartCommand(connectionInfo,
                sku, // Same SKU - duplicate
                "Second Part",
                "Second Description",
                "Manufacturer B",
                "Category B",
                10,
                30,
                true);

            Assert.ThrowsAsync<DataException>(async () =>
                await TestingContext.commandBus.DispatchAsync<RegisterPartCommand, RegisterPartCommandResult>(command2));

            // Cleanup
            var removeCommand = new RemovePartCommand(connectionInfo, result1.Id);
            await TestingContext.commandBus.DispatchAsync(removeCommand);
            this.CheckNotifications(1);
        }
    }

}
