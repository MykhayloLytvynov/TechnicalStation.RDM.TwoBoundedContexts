using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Customer.Unregister
{
    public class UnregisterCustomerCommand : CommandBase
    {
        protected int customerId;

        // reason

        public int CustomerId
        {
            get => customerId;
        }

        public UnregisterCustomerCommand(ConnectionInfo connectionInfo, int id) : base(connectionInfo)
        {
            this.customerId = id;
        }
    }
}
