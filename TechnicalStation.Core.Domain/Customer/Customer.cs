// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Customer.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Customer type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using Common.Domain;

namespace TechnicalStation.Core.Domain.Customer
{
    using Common.Domain.Entity;
    using Common.Domain.Rules.Common;
    using System;
    using TechnicalStation.Core.Domain.Car;
    using TechnicalStation.Core.Domain.Customer.Rules;


    /// <summary>
    /// The Customer
    /// </summary>
    public class Customer : EntityBase, Identifiable, IAggregateRoot
    {
        #region Fields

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



        public readonly List<Car> CarCollection = new List<Car>();


        #endregion

        /// <summary>
        /// Used while fetching the Customer object.
        /// </summary>
        public Customer() { }

        /// <summary>
        /// Old version used by anemic model oriented services.
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <param name="address"></param>
        /// <param name="phoneNumber"></param>
        public Customer(string firstName, string lastName, string address, string phoneNumber)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = address;
            this.PhoneNumber = phoneNumber;
        }

        public Customer(string firstName, string lastName, string address, string phoneNumber, ICustomerValidator customerValidator)
        {
            this.CheckRule(new FirstNameCannotBeLessThanTwoCharactersRule(firstName));
            this.CheckRule(new LastNameShouldNotBeEmptyRule(lastName));
            this.CheckRule(new ValidPhoneNumberRule(phoneNumber));

            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = address;
            this.PhoneNumber = phoneNumber;
            this.ModifyTime = DateTime.Now;

            customerValidator.Validate(this);
        }

        #region Methods

        public void CommitCreation(int id)
        {
            this.Id = id;
            var customerAddedEvent = new CustomerAddedDomainEvent(id, this.FirstName, this.LastName, this.Address, this.PhoneNumber, this.ModifyTime);

            this.AddEvent(customerAddedEvent);
        }

        public void DeleteCustomer()
        {
            if (this.CarCollection.Count > 0)
            {
                throw new Exception($"Customer cannot be unregistered, because he has {CarCollection.Count} registered vehicles. Unregister them first and try to run the operation again.");
            }

            var customerDeletedEvent = new CustomerDeletedDomainEvent(this.Id, this.FirstName, this.LastName);
            this.AddEvent(customerDeletedEvent);
        }

        public void UpdateCustomer(string firstName, string lastName, string address, string phoneNumber, DateTime versionDateTime, ICustomerValidator customerValidator)
        {
            if (this.ModifyTime > versionDateTime)
            {
                throw new Exception($"Customer {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            }

            string oldFirstName = this.FirstName;
            string oldLastName = this.LastName;
            string oldAddress = this.Address;
            string oldPhoneNumber = this.PhoneNumber;

            this.CheckRule(new FirstNameCannotBeLessThanTwoCharactersRule(firstName));
            this.CheckRule(new LastNameShouldNotBeEmptyRule(lastName));
            this.CheckRule(new ValidPhoneNumberRule(phoneNumber));

            this.FirstName = firstName;
            this.LastName = lastName;
            this.Address = address;
            this.PhoneNumber = phoneNumber;

            customerValidator.Validate(this);

            var customerUpdatedEvent = new CustomerUpdatedDomainEvent(this.Id, oldFirstName, firstName, oldLastName, lastName, oldAddress, address, oldPhoneNumber, phoneNumber);
            
            this.AddEvent(customerUpdatedEvent);
        }


        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var otherCustomer = (Customer)obj;
            return this.Id == otherCustomer.Id && this.FirstName == otherCustomer.FirstName
                && this.LastName == otherCustomer.LastName && this.Address == otherCustomer.Address
                && this.PhoneNumber == otherCustomer.PhoneNumber;
        }

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(Id, FirstName, LastName, Address, PhoneNumber, ModifyTime);
        //}

        #endregion

        public void AddCar(Car car)
        {
            this.CarCollection.Add(car);
            var domainEvent = new CarAddedDomainEvent(car.Id, car.CustomerId, car.Producer, car.Model, car.Color, car.Number, car.Year);
            this.AddEvent(domainEvent);
        }

        public void RemoveCar(int carId, ICarValidator validator)
        {
            Car car = this.GetCar(carId);
            validator.Validate(car);

            this.CarCollection.Remove(car);

            var domainEvent = new CarDeletedDomainEvent(car.Id, car.CustomerId);
            this.AddEvent(domainEvent);
        }

        public Car GetCar(int carId)
        {
            foreach (var car in CarCollection)
            {
                if (car.Id == carId)
                {
                    return car;
                }
            }

            throw new Exception($"CustomerId: {this.Id} does not own Car: {carId}.");
        }

        public Car ModifyCar(int carId, string model, string number, string producer, int year, string color,
            DateTime versionDateTime, ICarValidator carValidator)
        {
            Car oldValuesCar = this.GetCar(carId);

            if (oldValuesCar.ModifyTime > versionDateTime)
            {
                throw new Exception($"Customer {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            }

            Car newValuesCar = new Car(carId, this.Id, model, number, producer, year, color, carValidator);
                //carValidator.Validate(newValuesCar);
            this.UpdateCar(newValuesCar);
           

            var domainEvent =
                new CarUpdatedDomainEvent(newValuesCar.Id, newValuesCar.CustomerId,
                    oldValuesCar.Producer, newValuesCar.Producer,
                    oldValuesCar.Model, newValuesCar.Model,
                    oldValuesCar.Color, newValuesCar.Color,
                    oldValuesCar.Number, newValuesCar.Number,
                    oldValuesCar.Year, newValuesCar.Year);

            this.AddEvent(domainEvent);

            return newValuesCar;
        }

        protected void UpdateCar(Car car)
        {
            int index = this.CarCollection.FindIndex(c => c.Id == car.Id);

            if (index >= 0)
            {
                this.CarCollection[index] = car;
            }
            else
            {
                throw new Exception($"CustomerId: {this.Id} does not own Car: {car.Id}.");
            }
        }
    }
}