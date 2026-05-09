using TechnicalStation.Core.Application.Commands.PartConsumption.Confirm;
using TechnicalStation.Core.Application.Commands.PartConsumption.MarkAsFailed;
using TechnicalStation.Core.Application.Commands.PartConsumption.Modify;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartConsumption
{
    public class ModifyPartConsumptionCommandHandlerTester : ModifyPartConsumptionCommandHandlerTesterBase<ModifyPartConsumptionCommand>
    {
        protected override ModifyPartConsumptionCommand BuildCommand(int partConsumptionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifyPartConsumptionCommand(
                connectionInfo,
                partConsumptionId,
                notes: "notes",
                modifyTime);
        }
    }

    public class MarkAsFailedPartConsumptionCommandHandlerTester : ModifyPartConsumptionCommandHandlerTesterBase<MarkAsFailedPartConsumptionCommand>
    {
        private readonly string[] _failureReasons = new[]
        {
            "Inventory system timeout during consumption",
            "Insufficient stock available for consumption",
            "Stock level not found in inventory",
            "Network error communicating with inventory service",
            "Invalid stock level ID"
        };

        protected override MarkAsFailedPartConsumptionCommand BuildCommand(int partConsumptionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            string failureReason = _failureReasons[0];

            return new MarkAsFailedPartConsumptionCommand(
                connectionInfo,
                partConsumptionId,
                failureReason: failureReason,
                modifyTime);
        }
    }

    public class ConfirmPartConsumptionCommandHandlerTester : ModifyPartConsumptionCommandHandlerTesterBase<ConfirmPartConsumptionCommand>
    {
        protected override ConfirmPartConsumptionCommand BuildCommand(int partConsumptionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ConfirmPartConsumptionCommand(
                connectionInfo,
                partConsumptionId,
                confirmedAt: DateTime.UtcNow,
                inventoryTransactionId: 1000, // Example transaction ID from Inventory BC
                modifyTime);
        }
    }

}
