using System.Threading.Tasks;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Worker.Register;
using TechnicalStation.Core.Application.Commands.Worker.Unregister;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Worker
{
    public class RegisterWorkerCommandHandlerTester : CommandHandlerTesterBase<RegisterWorkerCommand>
    {
        [Test]
        public async Task Handle()
        {
            var result = await this.Run();
            this.CheckNotifications(1);
            await this.RunCompensation(result.WorkerId);
        }

        public async Task RunCompensation(int workerId)
        {
            var compensationCommand = this.BuildCompensationCommand(workerId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterWorkerCommandResult> Run()
        {
            var command = this.BuildCommand();
            var result = await TestingContext.commandBus.DispatchAsync<RegisterWorkerCommand, RegisterWorkerCommandResult>(command);
            return result;
        }

        public RegisterWorkerCommand BuildCommand()
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterWorkerCommand(connectionInfo,
                "TrialWorkerFirstName35",
                "TrialWorkerLastName",
                "TrialWorkerAddress",
                "0951231231",
                "WorkerNotes");

            return command;
        }

        public UnregisterWorkerCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new UnregisterWorkerCommand(connectionInfo, id);

            return command;
        }
    }
}
