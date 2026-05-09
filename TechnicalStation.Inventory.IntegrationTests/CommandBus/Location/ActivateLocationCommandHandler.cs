using TechnicalStation.Inventory.Application.Commands.Location.Activate;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Location
{
    public class ActivateLocationCommandHandler : ModifyLocationCommandHandlerTesterBase<ActivateLocationCommand>
    {
        DeactivateLocationCommandHandler deactivateLocationCommandHandler = new DeactivateLocationCommandHandler();

        protected override ActivateLocationCommand BuildCommand(int locationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ActivateLocationCommand(connectionInfo, locationId, modifyTime);
        }

        public override async Task BeforeRun(int locationId, DateTime modifyTime)
        {
            await deactivateLocationCommandHandler.Run(locationId, modifyTime);
        }
    }
}
