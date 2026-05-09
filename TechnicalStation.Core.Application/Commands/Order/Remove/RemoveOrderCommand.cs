using Common.Application.Configuration.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;

namespace TechnicalStation.Core.Application.Commands.Order.Remove
{
    public class RemoveOrderCommand : CommandBase
    {
        private int orderId;

        public RemoveOrderCommand(ConnectionInfo connectionInfo, int orderId) : base(connectionInfo)
        {
            this.orderId = orderId;
        }

        public int OrderId => orderId;
    }
}
