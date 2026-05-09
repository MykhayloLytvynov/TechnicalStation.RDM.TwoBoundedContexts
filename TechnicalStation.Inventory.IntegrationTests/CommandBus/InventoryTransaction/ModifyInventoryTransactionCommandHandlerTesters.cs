using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.LinkToWork;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.MarkAsFailed;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Modify;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Reverse;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.InventoryTransaction
{
    public class ModifyInventoryTransactionCommandHandlerTester : ModifyInventoryTransactionCommandHandlerTesterBase<ModifyInventoryTransactionCommand>
    {
        protected override ModifyInventoryTransactionCommand BuildCommand(int inventoryTransactionId, int reversedTransactionId,
            DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifyInventoryTransactionCommand(connectionInfo, inventoryTransactionId, "notes", modifyTime);
        }
    }

    public class LinkToWorkInventoryTransactionCommandHandlerTester : ModifyInventoryTransactionCommandHandlerTesterBase<LinkToWorkInventoryTransactionCommand>
    {
        protected override LinkToWorkInventoryTransactionCommand BuildCommand(int inventoryTransactionId, int reversedTransactionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            // reversedTransactionId parameter is not used for LinkToWork command
            return new LinkToWorkInventoryTransactionCommand(
                connectionInfo,
                inventoryTransactionId,
                workId: 100,  // Example work ID
                modifyTime);
        }
    }

    public class ReverseInventoryTransactionCommandHandlerTester : ModifyInventoryTransactionCommandHandlerTesterBase<ReverseInventoryTransactionCommand>
    {
        protected override ReverseInventoryTransactionCommand BuildCommand(int inventoryTransactionId, int reversedTransactionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            // For Reverse command, we need both the transaction ID and the reversing transaction ID
            return new ReverseInventoryTransactionCommand(
                connectionInfo,
                inventoryTransactionId,
                reversingTransactionId: reversedTransactionId,  // Using the parameter
                reason: "Test reversal reason",
                reversedAt: DateTime.UtcNow,
                modifyTime);
        }
    }

    public class MarkAsFailedInventoryTransactionCommandHandlerTester : ModifyInventoryTransactionCommandHandlerTesterBase<MarkAsFailedInventoryTransactionCommand>
    {
        private readonly string[] _failureReasons = new[]
        {
            "Insufficient stock available",
            "Inventory system timeout",
            "Stock level not found",
            "Network connection lost",
            "Validation failed: quantity exceeds available"
        };

        protected override MarkAsFailedInventoryTransactionCommand BuildCommand(int inventoryTransactionId, int reversedTransactionId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            string failureReason = _failureReasons[0];

            return new MarkAsFailedInventoryTransactionCommand(
                connectionInfo,
                inventoryTransactionId,
                failureReason: failureReason,
                modifyTime);
        }
    }

}
