using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Worker.Register
{
    public class RegisterWorkerCommand : CommandBase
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

        public string Notes { get; private set; }
        public RegisterWorkerCommand(ConnectionInfo connectionInfo,
            string firstName,
            string lastName,
            string address,
            string phoneNumber,
            string notes) : base(connectionInfo)
        {
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            PhoneNumber = phoneNumber;
            Notes = notes;
        }


    }
}
