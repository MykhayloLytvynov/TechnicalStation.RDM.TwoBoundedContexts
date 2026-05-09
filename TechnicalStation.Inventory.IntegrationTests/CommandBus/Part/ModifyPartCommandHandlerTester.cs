using TechnicalStation.Inventory.Application.Commands.Part.Activate;
using TechnicalStation.Inventory.Application.Commands.Part.Deactivate;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Commands.Part.ModifyOptimalStockLevel;
using TechnicalStation.Inventory.Application.Commands.Part.ModifyReorderThreshold;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Part
{
    public class ModifyPartCommandHandlerTester : ModifyPartCommandHandlerTesterBase<ModifyPartCommand>
    {
        protected override ModifyPartCommand BuildCommand(int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifyPartCommand(connectionInfo,
                partId,
                "Updated Part Name",
                "Updated Description",
                "Updated Manufacturer",
                "Updated Category",
                modifyTime);
        }
    }

    public class ModifyPartReorderThresholdCommandHandlerTester : ModifyPartCommandHandlerTesterBase<ModifyPartReorderThresholdCommand>
    {
        protected override ModifyPartReorderThresholdCommand BuildCommand(int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifyPartReorderThresholdCommand(connectionInfo,
                partId,
                15, // New reorder threshold
                modifyTime);
        }
    }

    public class ActivatePartCommandHandlerTester : ModifyPartCommandHandlerTesterBase<ActivatePartCommand>
    {
        DeactivatePartCommandHandlerTester deactivatePartCommandHandler = new DeactivatePartCommandHandlerTester();

        protected override ActivatePartCommand BuildCommand(int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ActivatePartCommand(connectionInfo, partId, modifyTime);
        }

        public override async Task BeforeRun(int partId, DateTime modifyTime)
        {
                await deactivatePartCommandHandler.Run(partId, modifyTime);
        }
    }

    public class DeactivatePartCommandHandlerTester : ModifyPartCommandHandlerTesterBase<DeactivatePartCommand>
    {
        protected override DeactivatePartCommand BuildCommand(int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new DeactivatePartCommand(connectionInfo, partId, modifyTime);
        }
    }

    public class ModifyPartOptimalStockLevelCommandHandlerTester : ModifyPartCommandHandlerTesterBase<ModifyPartOptimalStockLevelCommand>
    {
        protected override ModifyPartOptimalStockLevelCommand BuildCommand(int partId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifyPartOptimalStockLevelCommand(connectionInfo,
                partId,
                40, // New optimal stock level
                modifyTime);
        }
    }
}
