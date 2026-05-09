using Common.Application.Configuration.Commands;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartConsumption
{
    public abstract class ModifyPartConsumptionCommandHandlerTesterBase<TCommand> : RegisterPartConsumptionCommandHandlerTester where TCommand : CommandBase
    {
        protected override async Task RunAfterPartConsumptionRegistration(int partConsumptionId, DateTime modifyTime)
        {
            await this.BeforeRun(partConsumptionId, modifyTime);

            var command = this.BuildCommand(partConsumptionId, modifyTime);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int partConsumptionId, DateTime timeStamp)
        {

        }

        protected abstract TCommand BuildCommand(int partConsumptionId, DateTime modifyTime);
    }
}
