using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Location;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    public abstract class ModifyStockLevelCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        private RegisterSupplyItemCommandHandlerTester registerSupplyItemCommandHandlerTester = new RegisterSupplyItemCommandHandlerTester();
        private RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();
        private RegisterPartCommandHandlerTester registerPartCommandHandlerTester = new RegisterPartCommandHandlerTester();
        private RegisterLocationCommandHandlerTester registerLocationCommandHandlerTester = new RegisterLocationCommandHandlerTester();
        private RegisterStockLevelCommandHandlerTester registerStockLevelCommandHandlerTester = new RegisterStockLevelCommandHandlerTester();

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
            int supplyItemId = registerSupplyItemResult.Id;
            int initialQuantity = 100;
            this.CheckNotifications(1);

            var registerLocationCommandResult = await registerLocationCommandHandlerTester.Run();
            int locationId = registerLocationCommandResult.Id;
            this.CheckNotifications(1);

            var result = await this.registerStockLevelCommandHandlerTester.Run(supplyItemId, partId, locationId, initialQuantity);
            int stockLevelId = result.Id;
            this.CheckNotifications(1);

            await this.Run(stockLevelId, supplyItemId, supplyId, partId, DateTime.Now);


            await this.registerStockLevelCommandHandlerTester.RunCompensation(stockLevelId);
            await this.registerLocationCommandHandlerTester.RunCompensation(locationId);
            await this.registerSupplyItemCommandHandlerTester.RunCompensation(supplyItemId, supplyId);
            await registerPartCommandHandlerTester.RunCompensation(partId);
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public virtual async Task Run(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime timeStamp)
        {
            await this.BeforeRun(stockLevelId, supplyItemId, supplyId, partId, timeStamp);

            var command = this.BuildCommand(stockLevelId, supplyItemId, supplyId, partId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime);
    }
}
