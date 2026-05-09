using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class SupplierRepository : RepositoryBase<Supplier>, ISupplierRepository
	{
	
	
		public SupplierRepository() : base()
		{
		}
		
		public SupplierRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
		
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, Supplier supplier)
		{
			dbCommand.AddParameter("@Name", supplier.Name);
			dbCommand.AddParameter("@ContactPerson", supplier.ContactPerson);
			dbCommand.AddParameter("@PhoneNumber", supplier.PhoneNumber);
			dbCommand.AddParameter("@Address", supplier.Address);
			dbCommand.AddParameter("@Email", supplier.Email);
			dbCommand.AddParameter("@Website", supplier.Website);
			dbCommand.AddParameter("@IsActive", supplier.IsActive);
			dbCommand.AddParameter("@CreateTime", supplier.CreateTime);
			dbCommand.AddParameter("@ModifyTime", supplier.ModifyTime);
			
			
		}
		
		protected async override Task<Supplier> GetAsync(int id)
		{
			Supplier supplier = await base.GetAsync(id);
			
			
			
			return supplier;
		}
		
		/// <summary>
		/// Method GetByName returns Supplier.
		/// </summary>
		public virtual async Task<Supplier> GetByNameAsync(string name)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Name", "=", $"'{name}'", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<Supplier> collection = await this.databaseContext.ExecuteReaderAsync<Supplier>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<Supplier> UpdateSupplierAddressAsync(int supplierId, string address)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}Address", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplierId);
			sqlCommand.AddParameter("@Address", address);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplierId);
		}
		public virtual async Task<Supplier> UpdateSupplierPhoneNumberAsync(int supplierId, string phoneNumber)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}PhoneNumber", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplierId);
			sqlCommand.AddParameter("@PhoneNumber", phoneNumber);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplierId);
		}
		public virtual async Task<Supplier> UpdateSupplierEmailAsync(int supplierId, string email)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}Email", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplierId);
			sqlCommand.AddParameter("@Email", email);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplierId);
		}
		public virtual async Task<Supplier> UpdateSupplierWebsiteAsync(int supplierId, string? website)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}Website", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplierId);
			sqlCommand.AddParameter("@Website", website);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplierId);
		}
		
		
		
	}
}

