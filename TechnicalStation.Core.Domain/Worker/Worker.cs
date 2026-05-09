// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Worker.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Worker type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using Common.Domain;
using TechnicalStation.Core.Domain.Customer.Rules;

namespace TechnicalStation.Core.Domain.Worker
{
    using Common.Domain.Entity;
    using Common.Domain.Rules.Common;
    using System;
    using TechnicalStation.Core.Domain.Car;
    using TechnicalStation.Core.Domain.Customer;
    using TechnicalStation.Core.Domain.Order;


    /// <summary>
    /// The Worker
    /// </summary>
    public class Worker : EntityBase, Identifiable, IAggregateRoot
    {
        #region Fields

        /// <summary>
        /// Gets or sets the  id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the  first name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the  last name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the  address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the  phone number
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the  notes
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the  modify time
        /// </summary>
        public DateTime ModifyTime { get; set; } = DateTime.Now;


        #endregion

        public Worker() { }

        public Worker(string firstName, string lastName, string address, string phoneNumber, string notes, IWorkerValidator customerValidator)
        {
            this.CheckRule(new FirstNameCannotBeLessThanTwoCharactersRule(firstName));
            this.CheckRule(new LastNameShouldNotBeEmptyRule(lastName));
            this.CheckRule(new ValidPhoneNumberRule(phoneNumber));

            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = address;
            this.PhoneNumber = phoneNumber;
            this.ModifyTime = DateTime.Now;
            this.Notes = notes;

            customerValidator.Validate(this);
        }

        #region Methods
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var otherWorker = (Worker)obj;
            return this.Id == otherWorker.Id &&
            this.FirstName == otherWorker.FirstName &&
            this.LastName == otherWorker.LastName &&
            this.Address == otherWorker.Address &&
            this.PhoneNumber == otherWorker.PhoneNumber &&
            this.Notes == otherWorker.Notes;
        }

        #endregion

        public void CommitCreation(int workerId)
        {
            this.Id = workerId;
            var workerAddedEvent = new WorkerAddedDomainEvent(workerId, this.FirstName, this.LastName, this.Address, this.PhoneNumber, this.Notes, this.ModifyTime);

            this.AddEvent(workerAddedEvent);
        }

        public Worker UpdateWorker(int workerId,
            string firstName,
            string lastName,
            string address,
            string phoneNumber,
            string notes,
            DateTime versionDateTime,
            IWorkerValidator workerValidator)
        {
            if (this.ModifyTime > versionDateTime)
            {
                throw new Exception($"Worker {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            }

            this.CheckRule(new FirstNameCannotBeLessThanTwoCharactersRule(firstName));
            this.CheckRule(new LastNameShouldNotBeEmptyRule(lastName));
            this.CheckRule(new ValidPhoneNumberRule(phoneNumber));

            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = address;
            this.PhoneNumber = phoneNumber;
            this.Notes = notes;

            workerValidator.Validate(this);

            var workerUpdatedEvent = new WorkerUpdatedDomainEvent(this.Id, this.FirstName, this.LastName, this.Address, this.PhoneNumber, this.Notes, this.ModifyTime);

            this.AddEvent(workerUpdatedEvent);
            return this;
        }

        public void DeleteWorker(IWorkerValidator validator)
        {
            validator.Validate(this);

            var workerDeletedEvent = new WorkerDeletedDomainEvent(this.Id, this.FirstName, this.LastName);
            this.AddEvent(workerDeletedEvent);
        }
    }
}