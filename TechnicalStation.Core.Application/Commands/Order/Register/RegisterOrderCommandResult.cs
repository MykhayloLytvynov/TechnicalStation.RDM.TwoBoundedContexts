using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Order.Register
{
    public class RegisterOrderCommandResult
    {
        protected int orderId;
        protected DateTime timeStamp;


        public RegisterOrderCommandResult(int orderId, int carId, DateTime startDate, DateTime finishDate, DateTime timeStamp)
        {
            this.orderId = orderId;
            this.CarId = carId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            this.timeStamp = timeStamp;
        }

        public int OrderId => orderId;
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


        public DateTime TimeStamp => timeStamp;
    }
}
