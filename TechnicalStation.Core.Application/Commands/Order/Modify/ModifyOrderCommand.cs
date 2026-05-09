using Common.Application.Configuration.Commands;
using Common.Application.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Order.Modify
{
    public class ModifyOrderCommand : CommandBase
    {
        public int OrderId { get; protected set; }
        /// <summary>
        /// Gets or sets the  customer id
        /// </summary>
        public int CustomerId { get; private set; }

        /// <summary>
        /// Gets or sets the  car id
        /// </summary>
        public int CarId { get; private set; }

        /// <summary>
        /// Gets or sets the  start date
        /// </summary>
        public DateTime StartDate { get; private set; } = DateTime.Now;
        public DateTime FinishDate { get; set; } = DateTime.Now;
        public DateTime TimeStamp { get; private set; }


        public ModifyOrderCommand(ConnectionInfo connectionInfo,
            int orderId, int customerId, int carId, DateTime startDate, DateTime finishDate, DateTime timeStamp) : base(connectionInfo)
        {
            this.OrderId = orderId;
            this.CustomerId = customerId;
            this.CarId = carId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            this.TimeStamp = timeStamp;
        }
    }
}
