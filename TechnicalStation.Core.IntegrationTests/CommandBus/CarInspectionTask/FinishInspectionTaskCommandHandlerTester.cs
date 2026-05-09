using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.FinishInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    public class FinishInspectionTaskCommandHandlerTester :
        ModifyCarInspectionTaskCommandHandlerTesterBase<FinishInspectionTaskCommand>
    {
        private StartInspectionTaskCommandHandlerTester startInspectionTaskCommandHandlerTester =
            new StartInspectionTaskCommandHandlerTester();

        public async override Task BeforeRun(int carInspectionTaskId, DateTime timeStamp)
        {
            await startInspectionTaskCommandHandlerTester.Run(carInspectionTaskId, timeStamp);
        }

        protected override FinishInspectionTaskCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new FinishInspectionTaskCommand(connectionInfo,
                carInspectionTaskId,
                DateTime.Now.AddDays(8),
                timeStamp);

            return command;
        }
    }
}
