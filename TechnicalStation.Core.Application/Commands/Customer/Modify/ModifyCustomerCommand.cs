using Common.Application.Configuration.Commands;
using Common.Application.Configuration;
using System;

namespace TechnicalStation.Core.Application.Commands.Customer.Modify
{
    public class ModifyCustomerCommand : CommandBase
    {
        public int CustomerId { get; protected set; }
        /// <summary>
        /// Gets or sets the  first name
        /// </summary>
        public string FirstName { get; private set; }

        /// <summary>
        /// Gets or sets the  last name
        /// </summary>
        public string LastName { get; private set; }

        /// <summary>
        /// Gets or sets the  address
        /// </summary>
        public string Address { get; private set; }

        /// <summary>
        /// Gets or sets the  phone number
        /// </summary>
        public string PhoneNumber { get; private set; }

        public DateTime TimeStamp { get; private set; }

        public ModifyCustomerCommand(ConnectionInfo connectionInfo,
            int customerId,
            string firstName,
            string lastName,
            string address,
            string phoneNumber,
            DateTime timeStamp) : base(connectionInfo)
        {
            this.CustomerId = customerId;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            PhoneNumber = phoneNumber;
            this.TimeStamp = timeStamp;
        }
    }
}
