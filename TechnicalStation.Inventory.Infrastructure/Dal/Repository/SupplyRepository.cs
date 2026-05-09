using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;
using TechnicalStation.Inventory.Domain.SupplyItem;


namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class SupplyRepository : RepositoryBase<Supply>, ISupplyRepository
	{
		ISupplyItemRepository supplyItemRepository;
		
		
		public SupplyRepository() : base()
		{
		}
		
		public SupplyRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
		{
			this.supplyItemRepository = new SupplyItemRepository(databaseContext);
			
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, Supply supply)
		{
			dbCommand.AddParameter("@SupplierId", supply.SupplierId);
			dbCommand.AddParameter("@ScheduledDeliveryDate", supply.ScheduledDeliveryDate);
			dbCommand.AddParameter("@ActualDeliveryDate", supply.ActualDeliveryDate);
			dbCommand.AddParameter("@InvoiceNumber", supply.InvoiceNumber);
			dbCommand.AddParameter("@Status", supply.Status);
			dbCommand.AddParameter("@CreateTime", supply.CreateTime);
			dbCommand.AddParameter("@ModifyTime", supply.ModifyTime);
			
			
		}
		
		protected async override Task<Supply> GetAsync(int id)
		{
			Supply supply = await base.GetAsync(id);
			
			List<SupplyItem> supplyItemCollection = await this.supplyItemRepository.GetCollectionBySupplyIdAsync(id);
			supply.SupplyItemCollection.AddRange(supplyItemCollection);
			
			
			return supply;
		}
		
		/// <summary>
		/// Method GetBySupplierIdAndScheduledDate returns Supply.
		/// </summary>
		public virtual async Task<Supply> GetBySupplierIdAndScheduledDateAsync(int supplierId, DateTime scheduledDeliveryDate)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "SupplierId", "=", $"{supplierId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "ScheduledDeliveryDate", "=", $"{this.databaseContext.TranslateDate(scheduledDeliveryDate)}", true)); //"yyyy-MM-dd hh:mm:ss"


            string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<Supply> collection = await this.databaseContext.ExecuteReaderAsync<Supply>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		public virtual async Task<Supply> UpdateSupplyInvoiceNumberAsync(int supplyId, string? invoiceNumber)
		{
			// Define the procedure.
			string queryCommand = string.Format("Update{0}InvoiceNumber", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplyId);
			sqlCommand.AddParameter("@InvoiceNumber", invoiceNumber);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplyId);
		}
		
		public virtual async Task<Supply> ScheduleSupplyAsync(int supplyId , DateTime scheduledDeliveryDate)
		{
			// Define the procedure.
			string queryCommand = string.Format("ScheduleSupply", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplyId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ScheduledDeliveryDate", scheduledDeliveryDate);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplyId);
		}
		
		public virtual async Task<Supply> ReceiveSupplyAsync(int supplyId , DateTime? actualDeliveryDate)
		{
			// Define the procedure.
			string queryCommand = string.Format("ReceiveSupply", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplyId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ActualDeliveryDate", actualDeliveryDate.Value);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplyId);
		}
		
		public virtual async Task<Supply> PartiallyReceiveSupplyAsync(int supplyId , DateTime? actualDeliveryDate)
		{
			// Define the procedure.
			string queryCommand = string.Format("PartiallyReceiveSupply", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplyId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			sqlCommand.AddParameter("@ActualDeliveryDate", actualDeliveryDate.Value);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplyId);
		}
		
		public virtual async Task<Supply> CancelSupplyAsync(int supplyId )
		{
			// Define the procedure.
			string queryCommand = string.Format("CancelSupply", this.conceptName);
			IDbCommand sqlCommand = this.databaseContext.GetCommand(queryCommand);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			
			// Set the parameters.
			sqlCommand.AddParameter("@Id", supplyId);
			sqlCommand.AddParameter("@ModifyTime", DateTime.Now);
			
			
			// Execute the procedure.
			await this.databaseContext.ExecuteCommandAsync(sqlCommand);
			
			// Return result;
			return await this.GetAsync(supplyId);
		}
		
		
		
	}
}

