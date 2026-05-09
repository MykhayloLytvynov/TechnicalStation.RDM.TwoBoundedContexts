using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Worker.Unregister
{
    public class UnregisterWorkerCommand : CommandBase
    {
        protected int workerId;

        // reason

        public int WorkerId
        {
            get => workerId;
        }

        public UnregisterWorkerCommand(ConnectionInfo connectionInfo, int id) : base(connectionInfo)
        {
            this.workerId = id;
        }
    }
}
