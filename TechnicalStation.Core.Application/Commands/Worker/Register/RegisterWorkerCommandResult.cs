using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Worker.Register
{
    public class RegisterWorkerCommandResult
    {
        protected int workerId;
        protected DateTime timeStamp;

        public RegisterWorkerCommandResult(int workerId, DateTime timeStamp)
        {
            this.workerId = workerId;
            this.timeStamp = timeStamp;
        }

        public int WorkerId => workerId;

        public DateTime TimeStamp => timeStamp;
    }
}
