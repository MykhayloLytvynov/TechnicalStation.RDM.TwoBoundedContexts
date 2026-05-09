using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Car.Register
{
    public class RegisterCarCommandResult
    {
        protected int carId;
        protected DateTime timeStamp;

        public RegisterCarCommandResult(int customerId, DateTime timeStamp)
        {
            this.carId = customerId;
            this.timeStamp = timeStamp;
        }

        public int CarId => carId;

        public DateTime TimeStamp => timeStamp;
    }
}
