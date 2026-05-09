using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    public class ModifyCarInspectionTaskCommandHandlerTester : ModifyCarInspectionTaskCommandHandlerTesterBase<ModifyCarInspectionTaskCommand>
    {
        protected override ModifyCarInspectionTaskCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyCarInspectionTaskCommand(connectionInfo,
                carInspectionTaskId,
                "Engine",
                "Engine sub system",
                timeStamp);

            return command;
        }
    }
}
