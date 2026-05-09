using TechnicalStation.Inventory.Application.Commands.SupplyItem.Modify;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem
{
    public class ModifySupplyItemCommandHandlerTester : ModifySupplyItemCommandHandlerTesterBase<ModifySupplyItemCommand>
    {
        protected override ModifySupplyItemCommand BuildCommand(int supplyItemId, int supplyId, int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifySupplyItemCommand(connectionInfo,
                supplyItemId,
                supplyId,
                partId: partId, // Would need actual partId
                quantity: 150,
                unitCost: 22.99m,
                sellingPrice: 35.99m,
                batchNumber: $"UPDATED-BATCH-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
                manufactureDate: DateTime.UtcNow.AddMonths(-2),
                expiryDate: DateTime.Now.AddDays(3), // This matches your parameter
                modifyTime);
        }
    }
}
