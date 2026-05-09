using TechnicalStation.Core.Application.Commands.CarInspectionTask.ScheduleInspectionTask;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    public class ScheduleCarInspectionTaskCommandHandlerTester : 
        ModifyCarInspectionTaskCommandHandlerTesterBase<ScheduleInspectionTaskCommand>
    {
        protected override ScheduleInspectionTaskCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ScheduleInspectionTaskCommand(connectionInfo,
                carInspectionTaskId,
                DateTime.Now.AddDays(2),
                timeStamp);

            return command;
        }
    }
}
