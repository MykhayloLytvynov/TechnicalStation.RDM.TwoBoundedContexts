using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Worker.Modify;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Worker
{
    [TestFixture]
    public class ModifyWorkerCommandHandlerTester : CommandHandlerTesterBase<ModifyWorkerCommand>
    {
        private RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester = new RegisterWorkerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var result = await this.registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            await this.Run(result.WorkerId, result.TimeStamp);

            await this.registerWorkerCommandHandlerTester.RunCompensation(result.WorkerId);
        }

        public async Task Run(int id, DateTime timeStamp)
        {
            var command = this.BuildCommand(id, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyWorkerCommand BuildCommand(int id, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyWorkerCommand(connectionInfo,
                id,
                "TrialModifiedWorkerFirstName",
                "TrialModifiedWorkerLastName",
                "TrialModifiedWorkerAddress",
                "0951231231",
                "ModifiedWorkerNotes",
                timeStamp);

            return command;
        }
    }
}
