using Common.Application.Configuration.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;

namespace TechnicalStation.Core.Application.Commands.Order.Register
{
    public class RegisterOrderCommand : CommandBase
    {
        /// <summary>
        /// Gets or sets the  customer id
        /// </summary>
        public int CustomerId { get; private set; }

        /// <summary>
        /// Gets or sets the  car id
        /// </summary>
        public int CarId { get; private set; }

        public DateTime StartDate { get; private set; } = DateTime.Now;
        public DateTime FinishDate { get; set; } = DateTime.Now;


        public RegisterOrderCommand(ConnectionInfo connectionInfo, 
            int customerId, int carId, DateTime startDate, DateTime finishDate) : base(connectionInfo)
        {
            this.CustomerId = customerId;
            this.CarId = carId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
        }
    }
}
