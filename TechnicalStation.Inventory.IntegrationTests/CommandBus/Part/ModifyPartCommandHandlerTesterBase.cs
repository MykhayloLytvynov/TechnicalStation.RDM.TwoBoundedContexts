using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Part
{
    public abstract class ModifyPartCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerPartResult = await registerPartCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int partId = registerPartResult.Id;

            await this.Run(partId, registerPartResult.ModifyTime);

            // Compensation
            await registerPartCommandHandlerTester.RunCompensation(partId);
        }

        public virtual async Task Run(int partId, DateTime timeStamp)
        {
            await this.BeforeRun(partId, timeStamp);

            var command = this.BuildCommand(partId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int partId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int partId, DateTime modifyTime);
    }
}
