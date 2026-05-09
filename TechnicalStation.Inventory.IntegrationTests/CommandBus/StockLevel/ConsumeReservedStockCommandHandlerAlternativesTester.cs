using TechnicalStation.Inventory.Application.Commands.StockLevel.ConsumeReserved;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    internal class ConsumeReservedInvalidQuantityStockCommandHandlerTester : ModifyStockLevelCommandHandlerAlternativeTesterBase<ConsumeReservedCommand, Exception>
    {
        ReserveStockCommandHandlerTester reserveStockCommandHandlerTester = new ReserveStockCommandHandlerTester();

        protected override ConsumeReservedCommand BuildCommand(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();

            return new ConsumeReservedCommand(
                connectionInfo,
                stockLevelId,
                quantity: 20, // Reserved 10 units
                modifyTime);
        }

        public override async Task BeforeRun(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            await this.reserveStockCommandHandlerTester.Run(stockLevelId, supplyItemId, supplyId, partId, modifyTime);
        }
    }
}
