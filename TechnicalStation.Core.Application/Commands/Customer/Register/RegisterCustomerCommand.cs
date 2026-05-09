using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Customer.Register
{
    public class RegisterCustomerCommand : CommandBase
    {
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

        public RegisterCustomerCommand(ConnectionInfo connectionInfo,
            string firstName,
            string lastName,
            string address,
            string phoneNumber) : base(connectionInfo)
        {
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            PhoneNumber = phoneNumber;
        }
    }
}
