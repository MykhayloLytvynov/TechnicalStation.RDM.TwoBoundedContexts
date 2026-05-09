using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Infrastructure.Dal.Repository
{
	public class SupplyItemRepository : RepositoryBase<SupplyItem>, ISupplyItemRepository
	{
		public SupplyItemRepository() : base()
		{
		}
		
		public SupplyItemRepository(IDatabaseContext databaseContext, bool isCacheable = false) : base(databaseContext, isCacheable)
		{
		}
		
		protected override void AddInputParameterCollection(IDbCommand dbCommand, SupplyItem supplyItem)
		{
			dbCommand.AddParameter("@SupplyId", supplyItem.SupplyId);
			dbCommand.AddParameter("@PartId", supplyItem.PartId);
			dbCommand.AddParameter("@Quantity", supplyItem.Quantity);
			dbCommand.AddParameter("@UnitCost", supplyItem.UnitCost);
			dbCommand.AddParameter("@SellingPrice", supplyItem.SellingPrice);
			dbCommand.AddParameter("@BatchNumber", supplyItem.BatchNumber);
			dbCommand.AddParameter("@ManufactureDate", supplyItem.ManufactureDate);
			dbCommand.AddParameter("@ExpiryDate", supplyItem.ExpiryDate);
			dbCommand.AddParameter("@QuantityReceived", supplyItem.QuantityReceived);
			dbCommand.AddParameter("@CreateTime", supplyItem.CreateTime);
			dbCommand.AddParameter("@ModifyTime", supplyItem.ModifyTime);
			
			
		}
		
		/// <summary>
		/// Method GetCollectionBySupplyId returns List<SupplyItem>.
		/// </summary>
		public virtual async Task<List<SupplyItem>> GetCollectionBySupplyIdAsync(int supplyId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "SupplyId", "=", $"{supplyId}", false));
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<SupplyItem> collection = await this.databaseContext.ExecuteReaderAsync<SupplyItem>(command);
			
			return collection;
			
		}
		
		/// <summary>
		/// Method GetBySupplyIdAndPartId returns SupplyItem.
		/// </summary>
		public virtual async Task<SupplyItem> GetBySupplyIdAndPartIdAsync(int supplyId, int partId)
		{
			DbSelectQuery query = new DbSelectQuery(this.conceptName);
			
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "SupplyId", "=", $"{supplyId}", true));
			query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "PartId", "=", $"{partId}", true));
			
			
			string queryCommand = this.databaseContext.Translate(query);
			
			IDbCommand command = this.databaseContext.GetCommand(queryCommand);
			
			List<SupplyItem> collection = await this.databaseContext.ExecuteReaderAsync<SupplyItem>(command);
			
			if (collection.Count == 0)
			{
				return null;
			}
			
			return collection[0];
			
		}
		
		
	}
}

