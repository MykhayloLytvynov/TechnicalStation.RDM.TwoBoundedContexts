using TechnicalStation.Core.Application.Commands.CarInspectionTask.ModifyRequiredExpertise;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    public class ModifyCarInspectionTaskRequiredExpertiseCommandHandlerTester : ModifyCarInspectionTaskCommandHandlerTesterBase<ModifyCarInspectionTaskRequiredExpertiseCommand>
    {
        protected override ModifyCarInspectionTaskRequiredExpertiseCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyCarInspectionTaskRequiredExpertiseCommand(connectionInfo,
                carInspectionTaskId,
                "Engine123",
                timeStamp);

            return command;
        }
    }
}
