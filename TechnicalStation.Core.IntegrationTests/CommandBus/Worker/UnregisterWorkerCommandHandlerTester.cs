using NUnit.Framework;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Worker.Unregister;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Worker
{
    [TestFixture]
    public class UnregisterWorkerCommandHandlerTester : CommandHandlerTesterBase<UnregisterWorkerCommand>
    {
        private RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester =
            new RegisterWorkerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var result = await this.registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            await this.Run(result.WorkerId);
        }


        public async Task Run(int id)
        {
            var command = this.BuildCommand(id);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public UnregisterWorkerCommand BuildCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new UnregisterWorkerCommand(connectionInfo, id);

            return command;
        }
    }
}
