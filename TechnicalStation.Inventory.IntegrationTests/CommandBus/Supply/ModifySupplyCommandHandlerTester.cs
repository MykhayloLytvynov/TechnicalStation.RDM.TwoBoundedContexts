using TechnicalStation.Inventory.Application.Commands.Supply.Modify;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply
{
    public class ModifySupplyCommandHandlerTester : ModifySupplyCommandHandlerTesterBase<ModifySupplyCommand>
    {
        protected override ModifySupplyCommand BuildCommand(int supplyId, int supplierId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifySupplyCommand(connectionInfo, supplyId, supplierId, DateTime.Now.AddDays(3), modifyTime);
        }
    }
}
