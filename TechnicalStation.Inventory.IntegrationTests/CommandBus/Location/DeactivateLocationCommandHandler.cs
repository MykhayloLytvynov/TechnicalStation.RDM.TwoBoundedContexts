using TechnicalStation.Inventory.Application.Commands.Location.Deactivate;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Location
{
    public class DeactivateLocationCommandHandler : ModifyLocationCommandHandlerTesterBase<DeactivateLocationCommand>
    {
        protected override DeactivateLocationCommand BuildCommand(int locationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new DeactivateLocationCommand(connectionInfo, locationId, modifyTime);
        }
    }
}
