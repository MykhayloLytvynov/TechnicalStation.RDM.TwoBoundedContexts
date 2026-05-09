// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Order.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Order type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using Common.Domain;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Domain.Order
{
    using Common.Domain.Entity;
    using Common.Domain.Rules.Common;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Net;
    using System.Reflection;
    using System.Runtime.ConstrainedExecution;
    using TechnicalStation.Core.Domain.Car;
    using TechnicalStation.Core.Domain.Customer;
    using TechnicalStation.Core.Domain.Customer.Rules;
    using TechnicalStation.Core.Domain.Extensions;
    using TechnicalStation.Core.Domain.Order.Rules;


    /// <summary>
    /// The Order
    /// </summary>
    public class Order : EntityBase, Identifiable, IAggregateRoot
    {
        #region Fields

        /// <summary>
        /// Gets or sets the  id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the  customer id
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the  car id
        /// </summary>
        public int CarId { get; set; }

        /// <summary>
        /// Gets or sets the  start date
        /// </summary>
        public DateTime StartDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  finish date
        /// </summary>
        public DateTime FinishDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the  modify time
        /// </summary>
        public DateTime ModifyTime { get; set; } = DateTime.Now;

        public readonly List<Work.Work> WorkCollection = new List<Work.Work>();

        #endregion

        public Order() { }

        public Order(int customerId, int carId, DateTime startDate, IOrderValidator orderValidator)
        {
            this.CustomerId = customerId;
            this.CarId = carId;
            this.StartDate = startDate;

            orderValidator.Validate(this);
        }


        #region Methods
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var otherOrder = (Order)obj;
            return this.Id == otherOrder.Id &&
            this.CustomerId == otherOrder.CustomerId &&
            this.CarId == otherOrder.CarId &&
            this.StartDate.RoundToSeconds() == otherOrder.StartDate.RoundToSeconds() &&
            this.FinishDate.RoundToSeconds() == otherOrder.FinishDate.RoundToSeconds();
        }

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(Id, CustomerId, CarId, StartDate, FinishDate, ModifyTime);
        //}

        #endregion

        public void CommitCreation(int orderId)
        {
            this.Id = orderId;
            var orderAddedEvent = new OrderAddedDomainEvent(orderId, this.CustomerId, this.CarId, this.StartDate, this.FinishDate, this.ModifyTime);

            this.AddEvent(orderAddedEvent);
        }

        //public void FinishOrder(DateTime finishDate, DateTime versionDateTime)
        //{
        //    if (this.ModifyTime > versionDateTime)
        //    {
        //        throw new Exception($"Order {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
        //    }

        //    this.FinishDate = finishDate;

        //    var orderFinishedEvent = new OrderFinishedDomainEvent(this.Id, finishDate);

        //    this.AddEvent(orderFinishedEvent);
        //}

        public void UpdateOrder(int customerId, int carId, DateTime startDate, DateTime finishDate, DateTime versionDateTime, IOrderValidator orderValidator)
        {
            if (this.ModifyTime > versionDateTime)
            {
                throw new Exception($"Order {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            }
            
            this.CheckRule(new StartDateCannotExceedFinishDateRule(startDate, finishDate));

            int oldCustomerId = this.CustomerId;
            int oldCarId = this.CarId;
            DateTime oldStartDate = this.StartDate;
            DateTime oldFinishDate = this.FinishDate;

            Order newValuesOrder = new Order(customerId, carId, startDate, orderValidator);

            this.CustomerId = customerId;
            this.CarId = carId;
            this.StartDate = startDate;
            this.FinishDate = finishDate;
            
            var orderUpdatedEvent = new OrderUpdatedDomainEvent(this.Id, this.CustomerId, oldCustomerId, this.CarId, oldCarId, this.StartDate, oldStartDate,
                this.FinishDate, oldFinishDate, versionDateTime);

            this.AddEvent(orderUpdatedEvent);
        }

        public void DeleteOrder()
        {
            if (this.WorkCollection.Count > 0)
            {
                throw new Exception($"Order cannot be removed, because he has {WorkCollection.Count} registered vehicles. Unregister them first and try to run the operation again.");
            }

            var orderDeletedEvent = new OrderDeletedDomainEvent(this.Id, this.CustomerId, this.CarId);

            this.AddEvent(orderDeletedEvent);
        }

        public void AddWork(Work.Work work)
        {
            this.WorkCollection.Add(work);

            var domainEvent = new WorkAddedDomainEvent(work.Id, work.OrderId, work.WorkerId, work.StartDate, work.FinishDate,
                work.Cost, work.SupplyExpenses, work.WorkExpenses, work.Description, work.Notes, work.ModifyTime);

            this.AddEvent(domainEvent);
        }

        public Work.Work UpdateWork(int workId, int orderId, int workerId, DateTime startDate, DateTime finishDate,
                double cost, double supplyExpenses, double workExpenses, string description, string notes, DateTime timeStamp, IWorkValidator workValidator) 
        {
            var existingWork = this.WorkCollection.FirstOrDefault(w => w.Id == workId);
            if (existingWork == null)
            {
                throw new Exception($"Work with ID {workId} not found.");
            }

            if (existingWork.ModifyTime > timeStamp)
            {
                throw new Exception($"Work {this.Id} was modified since {timeStamp.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            }

            WorkStatus workStatus = finishDate > startDate ? WorkStatus.Completed : WorkStatus.InProgress;

            Work.Work newValuesWork = new Work.Work(workId, orderId,workerId, startDate,finishDate,
                cost, supplyExpenses, workExpenses, description, notes, workStatus, workValidator);

            //workValidator.Validate(newValuesWork);
            this.UpdateWork(newValuesWork);
            
            var domainEvent = new WorkUpdatedDomainEvent(newValuesWork.Id, newValuesWork.OrderId, newValuesWork.WorkerId, newValuesWork.ModifyTime);

            this.AddEvent(domainEvent);

            return newValuesWork;
        }

        protected void UpdateWork(Work.Work work)
        {
            int index = this.WorkCollection.FindIndex(w => w.Id == work.Id);

            if (index >= 0)
            {
                this.WorkCollection[index] = work;
            }
            else
            {
                throw new Exception($"OrderId: {this.Id} does not own Work: {work.Id}.");
            }
        }

        public void RemoveWork(int workId)
        {
            Work.Work work = this.GetWork(workId);
            
            this.WorkCollection.Remove(work);

            var domainEvent = new WorkDeletedDomainEvent(work.Id, work.OrderId, work.WorkerId);
            this.AddEvent(domainEvent);
        }

        public Work.Work GetWork(int workId)
        {
            foreach (var work in WorkCollection)
            {
                if (work.Id == workId)
                {
                    return work;
                }
            }

            throw new Exception($"OrderId: {this.Id} does not have Work: {workId}.");
        }
    }
}