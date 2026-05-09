// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Supplier.cs" company="DNU">
//  DNU
// </copyright>
// <summary>
//   Defines the Supplier type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Common.Domain;
using Common.Domain.Entity;
using TechnicalStation.Inventory.Domain.Supplier.Rules;


namespace TechnicalStation.Inventory.Domain.Supplier
{


	/// <summary>
	/// The Supplier
	/// </summary>
	public class Supplier: EntityBase, Identifiable, IAggregateRoot
	{
		#region Fields
		
		/// <summary>
		/// Gets or sets the  name
		/// </summary>
		public string Name { get; set; }
		
		/// <summary>
		/// Gets or sets the  contact person
		/// </summary>
		public string ContactPerson { get; set; }
		
		/// <summary>
		/// Gets or sets the  phone number
		/// </summary>
		public string PhoneNumber { get; set; }
		
		/// <summary>
		/// Gets or sets the  address
		/// </summary>
		public string Address { get; set; }
		
		/// <summary>
		/// Gets or sets the  email
		/// </summary>
		public string Email { get; set; }
		
		/// <summary>
		/// Gets or sets the  website
		/// </summary>
		public string? Website { get; set; }
		
		/// <summary>
		/// Gets or sets the  is active
		/// </summary>
		public bool IsActive { get; set; }
		
		
		#endregion
		
		/// <summary>
		/// Used by SupplierRepository while fetching the Supplier object.
		/// </summary>
		public Supplier(){}
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Supplier(string name, string contactPerson, string phoneNumber, string address, string email, string? website, bool isActive, ISupplierValidator supplierValidator)
		{
			this.CheckRule(new NameCannotBeEmptyRule(name));
			this.CheckRule(new AddressCannotBeEmptyRule(address));
			this.CheckRule(new PhoneNumberCannotBeEmptyRule(phoneNumber));
			this.CheckRule(new EmailCannotBeEmptyRule(email));
			this.CheckRule(new WebsiteCannotBeEmptyRule(website));
			
			this.Name = name;
			this.ContactPerson = contactPerson;
			this.PhoneNumber = phoneNumber;
			this.Address = address;
			this.Email = email;
			this.Website = website;
			this.IsActive = isActive;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		/// <summary>
		/// Gets or sets the [SmallFieldName]
		/// </summary>
		public Supplier(int id, string name, string contactPerson, string phoneNumber, string address, string email, string? website, bool isActive, ISupplierValidator supplierValidator)
		{
			this.CheckRule(new NameCannotBeEmptyRule(name));
			this.CheckRule(new AddressCannotBeEmptyRule(address));
			this.CheckRule(new PhoneNumberCannotBeEmptyRule(phoneNumber));
			this.CheckRule(new EmailCannotBeEmptyRule(email));
			this.CheckRule(new WebsiteCannotBeEmptyRule(website));
			
			this.Id = id;
			this.Name = name;
			this.ContactPerson = contactPerson;
			this.PhoneNumber = phoneNumber;
			this.Address = address;
			this.Email = email;
			this.Website = website;
			this.IsActive = isActive;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
		}
		
		
		#region Methods
		
		public void CommitCreation(int id)
		{
			this.Id = id;
			var supplierAddedEvent = new CreateSupplierDomainEvent(this.Id, this.ModifyTime, this.Name, this.ContactPerson, this.Address, this.PhoneNumber, this.Email, this.Website);
			
			this.AddEvent(supplierAddedEvent);
		}
		
		public void DeleteSupplier()
		{
		
		
			var supplierDeletedEvent = new DeleteSupplierDomainEvent(this.Id, this.ModifyTime);
			this.AddEvent(supplierDeletedEvent);
		}
		
		public void UpdateSupplier(string name, string contactPerson, DateTime versionDateTime, ISupplierValidator supplierValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supplier {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			
			
			this.Name = name;
			this.ContactPerson = contactPerson;
			
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplierUpdatedEvent = new UpdateSupplierDomainEvent(this.Id, this.ModifyTime, this.Name, this.ContactPerson);
			this.AddEvent(supplierUpdatedEvent);
		}
		
		
		
		public void UpdateSupplierAddress(string address, DateTime versionDateTime, ISupplierValidator supplierValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supplier {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new AddressCannotBeEmptyRule(address));
			
			
			
			this.Address =  address;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplierAddressUpdatedEvent = new UpdateSupplierAddressDomainEvent(this.Id, this.ModifyTime, address);
			this.AddEvent(supplierAddressUpdatedEvent);
		}
		
		public void UpdateSupplierPhoneNumber(string phoneNumber, DateTime versionDateTime, ISupplierValidator supplierValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supplier {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new PhoneNumberCannotBeEmptyRule(phoneNumber));
			
			
			
			this.PhoneNumber =  phoneNumber;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplierPhoneNumberUpdatedEvent = new UpdateSupplierPhoneNumberDomainEvent(this.Id, this.ModifyTime, phoneNumber);
			this.AddEvent(supplierPhoneNumberUpdatedEvent);
		}
		
		public void UpdateSupplierEmail(string email, DateTime versionDateTime, ISupplierValidator supplierValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supplier {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new EmailCannotBeEmptyRule(email));
			
			
			
			this.Email =  email;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplierEmailUpdatedEvent = new UpdateSupplierEmailDomainEvent(this.Id, this.ModifyTime, email);
			this.AddEvent(supplierEmailUpdatedEvent);
		}
		
		public void UpdateSupplierWebsite(string? website, DateTime versionDateTime, ISupplierValidator supplierValidator)
		{
			if (this.ModifyTime > versionDateTime)
			{
				throw new Exception($"Supplier {this.Id} was modified since {versionDateTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {this.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
			}
			
			this.CheckRule(new WebsiteCannotBeEmptyRule(website));
			
			
			
			this.Website =  website;
			
			supplierValidator.Validate(this).GetAwaiter().GetResult();
			
			var supplierWebsiteUpdatedEvent = new UpdateSupplierWebsiteDomainEvent(this.Id, this.ModifyTime, website);
			this.AddEvent(supplierWebsiteUpdatedEvent);
		}
		
		
		
		
		#endregion
		
	}
}

