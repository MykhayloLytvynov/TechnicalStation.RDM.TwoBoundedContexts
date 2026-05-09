using Common.Application.Configuration.Commands;
using Common.Application.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Car.Remove
{
    public class RemoveCarCommand : CommandBase
    {
        protected int carId;

        protected int customerId;

        // reason

        public int CarId
        {
            get => carId;
        }

        public int CustomerId
        {
            get => customerId;
        }

        public RemoveCarCommand(ConnectionInfo connectionInfo, int customerId, int carId) : base(connectionInfo)
        {
            this.customerId = customerId;
            this.carId = carId;
        }
    }
}
