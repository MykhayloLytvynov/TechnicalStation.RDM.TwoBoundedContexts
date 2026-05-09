using TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    public class StartInspectionTaskCommandHandlerTester  : 
        ModifyCarInspectionTaskCommandHandlerTesterBase<StartInspectionTaskCommand>
    {
        private ScheduleCarInspectionTaskCommandHandlerTester scheduleCarInspectionTaskCommandHandlerTester =
            new ScheduleCarInspectionTaskCommandHandlerTester();

        public async override Task BeforeRun(int carInspectionTaskId, DateTime timeStamp)
        {
            await scheduleCarInspectionTaskCommandHandlerTester.Run(carInspectionTaskId, timeStamp);
        }

        protected override StartInspectionTaskCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new StartInspectionTaskCommand(connectionInfo,
                carInspectionTaskId,
                DateTime.Now.AddDays(4),
                timeStamp);

            return command;
        }
    }
}
