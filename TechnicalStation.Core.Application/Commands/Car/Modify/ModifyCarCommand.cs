using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.Car.Modify
{
    public class ModifyCarCommand : CommandBase
    {
        /// <summary>
        /// Gets or sets the  id
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets or sets the  customer id
        /// </summary>
        public int CustomerId { get; private set; }

        /// <summary>
        /// Gets or sets the  producer
        /// </summary>
        public string Producer { get; private set; }

        /// <summary>
        /// Gets or sets the  model
        /// </summary>
        public string Model { get; private set; }

        /// <summary>
        /// Gets or sets the  color
        /// </summary>
        public string Color { get; private set; }

        /// <summary>
        /// Gets or sets the  number
        /// </summary>
        public string Number { get; private set; }

        /// <summary>
        /// Gets or sets the  year
        /// </summary>
        public int Year { get; private set; }

        public DateTime ModifyTime { get; private set; }


        public ModifyCarCommand(ConnectionInfo connectionInfo,
            int id,
            int customerId,
            string producer,
            string model,
            string color,
            string number,
            int year,
            DateTime modifyTime) : base(connectionInfo)
        {
            this.Id = id;
            this.CustomerId = customerId;
            this.Producer = producer;
            this.Model = model;
            this.Color = color;
            this.Number = number;
            this.Year = year;
            ModifyTime = modifyTime;
        }
    }
}
