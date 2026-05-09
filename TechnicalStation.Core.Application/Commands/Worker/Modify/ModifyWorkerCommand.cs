using Common.Application.Configuration.Commands;
using Common.Application.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Worker.Modify
{
    public class ModifyWorkerCommand : CommandBase
    {
        public int WorkerId { get; protected set; }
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
        public DateTime TimeStamp { get; private set; }

        public ModifyWorkerCommand(ConnectionInfo connectionInfo,
            int workerId,
            string firstName,
            string lastName,
            string address,
            string phoneNumber,
            string notes,
            DateTime timeStamp) : base(connectionInfo)
        {
            this.WorkerId = workerId;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            PhoneNumber = phoneNumber;
            Notes = notes;
            this.TimeStamp = timeStamp;
        }


    }
}
