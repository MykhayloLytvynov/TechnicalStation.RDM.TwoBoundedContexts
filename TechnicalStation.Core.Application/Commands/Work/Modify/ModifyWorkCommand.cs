using Common.Application.Configuration.Commands;
using Common.Application.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Application.Commands.Work.Modify
{
    public class ModifyWorkCommand : CommandBase
    {
        public int WorkId { get; protected set; }
        /// <summary>
        /// Gets or sets the  order id
        /// </summary>
        public int OrderId { get; private set; }

        /// <summary>
        /// Gets or sets the  worker id
        /// </summary>
        public int WorkerId { get; private set; }

        /// <summary>
        /// Gets or sets the  start date
        /// </summary>
        public DateTime StartDate { get; private set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  finish date
        /// </summary>
        public DateTime FinishDate { get; private set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  cost
        /// </summary>
        public double Cost { get; private set; } = 0;

        /// <summary>
        /// Gets or sets the  supply expenses
        /// </summary>
        public double SupplyExpenses { get; private set; } = 0;

        /// <summary>
        /// Gets or sets the  work expenses
        /// </summary>
        public double WorkExpenses { get; private set; } = 0;

        /// <summary>
        /// Gets or sets the  description
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets or sets the  notes
        /// </summary>
        public string Notes { get; private set; }

        public DateTime TimeStamp { get; private set; }

        public ModifyWorkCommand(ConnectionInfo connectionInfo, int workId, int orderId, int workerId,
            DateTime startDate, DateTime finishDate, double cost, double supplyExpenses, double workExpenses,
            string description, string notes, DateTime timeStamp) : base(connectionInfo)
        {
            this.WorkId = workId;
            this.OrderId = orderId;
            this.WorkerId = workerId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            this.Cost = cost;
            this.SupplyExpenses = supplyExpenses;
            this.WorkExpenses = workExpenses;
            this.Description = description;
            this.Notes = notes;
            this.TimeStamp = timeStamp;
        }
    }
}
