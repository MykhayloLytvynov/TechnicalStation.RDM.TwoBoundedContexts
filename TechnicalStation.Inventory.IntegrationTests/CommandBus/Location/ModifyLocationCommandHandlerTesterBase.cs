using Common.Application.Configuration.Commands;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Location
{
    public abstract class ModifyLocationCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        RegisterLocationCommandHandlerTester registerLocationCommandHandlerTester = new RegisterLocationCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerLocationResult = await registerLocationCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int locationId = registerLocationResult.Id;

            await this.Run(locationId, registerLocationResult.ModifyTime);

            // Compensation
            await registerLocationCommandHandlerTester.RunCompensation(locationId);
        }

        public virtual async Task Run(int locationId, DateTime timeStamp)
        {
            await this.BeforeRun(locationId, timeStamp);

            var command = this.BuildCommand(locationId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int locationId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int locationId, DateTime modifyTime);
    }
}
