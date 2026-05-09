using TechnicalStation.Inventory.Application.Commands.StockLevel.ReserveStock;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    public class ReserveStockCommandHandlerTester : ModifyStockLevelCommandHandlerTesterBase<ReserveStockCommand>
    {
        protected override ReserveStockCommand BuildCommand(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();

            return new ReserveStockCommand(
                connectionInfo,
                stockLevelId,
                quantity: 10, // Reserve 10 units
                modifyTime);
        }
    }
}
