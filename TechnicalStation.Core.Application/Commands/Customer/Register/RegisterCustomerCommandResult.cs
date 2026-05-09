using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Customer.Register
{
    public class RegisterCustomerCommandResult
    {
        protected int customerId;
        protected DateTime timeStamp;

        public RegisterCustomerCommandResult(int customerId, DateTime timeStamp)
        {
            this.customerId = customerId;
            this.timeStamp = timeStamp;
        }

        public int CustomerId => customerId;

        public DateTime TimeStamp => timeStamp;
    }
}
