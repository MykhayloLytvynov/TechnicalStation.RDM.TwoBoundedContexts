using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.InventoryTransaction
{
    public abstract class ModifyInventoryTransactionCommandHandlerTesterBase<TCommand> : RegisterInventoryTransactionCommandHandlerTester where TCommand : CommandBase
    {
        protected override async Task RunAfterRegister(int inventoryTransactionId, int reversedTransactionId, DateTime modifyTime)
        {
            await this.BeforeRun(inventoryTransactionId, reversedTransactionId, modifyTime);

            var command = this.BuildCommand(inventoryTransactionId, reversedTransactionId, modifyTime);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int inventoryTransactionId, int reversedTransactionId, DateTime timeStamp)
        {

        }

        protected abstract TCommand BuildCommand(int inventoryTransactionId, int reversedTransactionId, DateTime modifyTime);
    }
}
