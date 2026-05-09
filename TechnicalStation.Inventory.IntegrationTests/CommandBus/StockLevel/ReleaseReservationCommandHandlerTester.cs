using TechnicalStation.Inventory.Application.Commands.StockLevel.ReleaseReservation;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    internal class ReleaseReservationCommandHandlerTester : ModifyStockLevelCommandHandlerTesterBase<ReleaseReservationCommand>
    {
        ReserveStockCommandHandlerTester reserveStockCommandHandlerTester = new ReserveStockCommandHandlerTester();

        protected override ReleaseReservationCommand BuildCommand(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();

            return new ReleaseReservationCommand(
                connectionInfo,
                stockLevelId,
                quantity: 10, // Reserve 10 units
                modifyTime);
        }

        public override async Task BeforeRun(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            await this.reserveStockCommandHandlerTester.Run(stockLevelId, supplyItemId, supplyId, partId, modifyTime);
        }
    }
}
