using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location.Register;
using TechnicalStation.Inventory.Application.Commands.Location.Remove;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Location
{
    public class RegisterLocationCommandHandlerTester : CommandHandlerTesterBase<RegisterLocationCommand>
    {
        [Test]
        public async Task Handle()
        {
            var result = await this.Run();
            this.CheckNotifications(1);
            await this.RunCompensation(result.Id);
        }

        public async Task RunCompensation(int locationId)
        {
            var compensationCommand = this.BuildCompensationCommand(locationId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterLocationCommandResult> Run()
        {
            var command = this.BuildCommand();
            var result = await TestingContext.commandBus.DispatchAsync<RegisterLocationCommand, RegisterLocationCommandResult>(command);
            return result;
        }

        public RegisterLocationCommand BuildCommand()
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterLocationCommand(connectionInfo,
                "code",
                "name",
                "description",
                Domain.Location.LocationType.Warehouse,
                "Address",
                true);

            return command;
        }

        public RemoveLocationCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveLocationCommand(connectionInfo, id);

            return command;
        }
    }
}
