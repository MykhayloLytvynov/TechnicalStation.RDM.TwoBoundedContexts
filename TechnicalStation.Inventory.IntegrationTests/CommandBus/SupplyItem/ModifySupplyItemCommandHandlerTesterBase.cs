using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem
{
    public abstract class ModifySupplyItemCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        private RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();
        private RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();
        private RegisterSupplyItemCommandHandlerTester registerSupplyItemCommandHandlerTester = new RegisterSupplyItemCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerSupplierCommandHandlerTester = this.registerSupplyCommandHandlerTester.registerSupplierCommandHandlerTester;

            var registerSupplierCommandResult = await registerSupplierCommandHandlerTester.Run();
            int supplierId = registerSupplierCommandResult.Id;
            this.CheckNotifications(1);

            var registerSupplyCommandResult = await this.registerSupplyCommandHandlerTester.Run(supplierId);
            int supplyId = registerSupplyCommandResult.Id;
            this.CheckNotifications(1);

            var registerPartCommandResult = await this.registerPartCommandHandlerTester.Run();
            int partId = registerPartCommandResult.Id;
            this.CheckNotifications(1);

            var registerSupplyItemResult = await this.registerSupplyItemCommandHandlerTester.Run(supplyId, partId);
            this.CheckNotifications(1);
            int supplyItemId = registerSupplyItemResult.Id;

            await this.Run(supplyItemId, supplyId, partId, registerSupplyItemResult.ModifyTime);

            await this.registerSupplyItemCommandHandlerTester.RunCompensation(supplyItemId, supplyId);
            await registerPartCommandHandlerTester.RunCompensation(partId);
            await this.registerSupplyCommandHandlerTester.RunCompensation(supplyId);
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public virtual async Task Run(int supplyItemId, int supplyId, int partId, DateTime timeStamp)
        {
            await this.BeforeRun(supplyItemId, supplyId, timeStamp);

            var command = this.BuildCommand(supplyItemId, supplyId, partId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int supplyId, int supplierId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int supplyId, int supplierId, int partId, DateTime modifyTime);
    }
}
