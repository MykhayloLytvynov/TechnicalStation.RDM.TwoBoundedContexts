using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Work.Remove
{
    public class RemoveWorkCommand : CommandBase
    {
        protected int orderId;

        protected int workId;

        public RemoveWorkCommand(ConnectionInfo connectionInfo, int orderId, int workId) : base(connectionInfo)
        {
            this.orderId = orderId;
            this.workId = workId;
        }

        public int OrderId => orderId;

        public int WorkId => workId;
    }
}
