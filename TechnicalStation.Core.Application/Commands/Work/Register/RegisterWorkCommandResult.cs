using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Work.Register
{
    public class RegisterWorkCommandResult
    {
        protected int workId;
        protected int orderId;
        protected DateTime timeStamp;

        public RegisterWorkCommandResult(int orderId, int workId, DateTime timeStamp)
        {
            this.orderId = orderId;
            this.workId = workId;
            this.timeStamp = timeStamp;
        }

        public int WorkId => workId;

        public int OrderId => orderId;

        public DateTime TimeStamp => timeStamp;
        
    }
}
