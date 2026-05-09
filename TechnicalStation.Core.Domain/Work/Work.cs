// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Work.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Work type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using Common.Domain;

namespace TechnicalStation.Core.Domain.Work
{
    using Common.Domain.Entity;
    using System;
    using TechnicalStation.Core.Domain.Extensions;


    /// <summary>
    /// The Work
    /// </summary>
    public class Work : EntityBase, Identifiable
    {
        #region Fields

        /// <summary>
        /// Gets or sets the  id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the  order id
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Gets or sets the  worker id
        /// </summary>
        public int WorkerId { get; set; }

        /// <summary>
        /// Gets or sets the  start date
        /// </summary>
        public DateTime StartDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  finish date
        /// </summary>
        public DateTime FinishDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  cost
        /// </summary>
        public double Cost { get; set; } = 0;

        /// <summary>
        /// Gets or sets the  supply expenses
        /// </summary>
        public double SupplyExpenses { get; set; } = 0;

        /// <summary>
        /// Gets or sets the  work expenses
        /// </summary>
        public double WorkExpenses { get; set; } = 0;

        /// <summary>
        /// Gets or sets the  description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the  notes
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the  modify time
        /// </summary>
        public DateTime ModifyTime { get; set; } = DateTime.Now;

        public WorkStatus Status { get; set; } = WorkStatus.Pending;

        #endregion

        public Work() { }

        public Work(int workId, int orderId, int workerId,
            DateTime startDate, DateTime finishDate, double cost, double supplyExpenses, double workExpenses,
            string description, string notes, WorkStatus status, IWorkValidator validator)
        {
            this.Id = workId;
            this.OrderId = orderId;
            this.WorkerId = workerId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            this.Cost = cost;
            this.SupplyExpenses = supplyExpenses;
            this.WorkExpenses = workExpenses;
            this.Description = description;
            this.Notes = notes;
            this.ModifyTime = DateTime.Now;
            this.Status = status;

            validator.Validate(this);
        }

        public Work(int orderId, int workerId,
            DateTime startDate, DateTime finishDate, double cost, double supplyExpenses, double workExpenses,
            string description, string notes, IWorkValidator validator) 
        {
            this.OrderId = orderId;
            this.WorkerId = workerId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            this.Cost = cost;
            this.SupplyExpenses = supplyExpenses;
            this.WorkExpenses = workExpenses;
            this.Description = description;
            this.Notes = notes;
            this.ModifyTime = DateTime.Now;

            validator.Validate(this);
        }

        #region Methods
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var otherWork = (Work)obj;
            return this.Id == otherWork.Id &&
            this.OrderId == otherWork.OrderId &&
            this.WorkerId == otherWork.WorkerId &&
            this.StartDate.RoundToSeconds() == otherWork.StartDate.RoundToSeconds() &&
            this.FinishDate.RoundToSeconds() == otherWork.FinishDate.RoundToSeconds() &&
            this.Cost == otherWork.Cost &&
            this.SupplyExpenses == otherWork.SupplyExpenses &&
            this.Description == otherWork.Description &&
            this.Notes == otherWork.Notes;
        }
        #endregion
    }
}