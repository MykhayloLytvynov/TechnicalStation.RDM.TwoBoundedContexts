using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Customer;
using TechnicalStation.Core.Domain.Order;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
    public class OrderRepository : RepositoryBase<Order>, IOrderRepository
    {
        private IWorkRepository workRepository;

        public OrderRepository() : base()
        {
        }

        public OrderRepository(IDatabaseContext databaseContext, bool isCacheable = true) : base(databaseContext, isCacheable)
        {
            this.workRepository = new WorkRepository(databaseContext);
        }

        protected async override Task<Order> GetAsync(int id)
        {
            Console.WriteLine($"GetAsync. {this.GetType().Name}. IsCacheable:{this.isCacheable}");

            Order order = await base.GetAsync(id);
            List<Work> workCollection = await this.workRepository.GetCollectionByOrderId(id);
            order.WorkCollection.AddRange(workCollection);

            return order;
        }

        protected override void AddInputParameterCollection(IDbCommand dbCommand, Order order)
        {
            dbCommand.AddParameter("@CustomerId", order.CustomerId);
            dbCommand.AddParameter("@CarId", order.CarId);
            dbCommand.AddParameter("@StartDate", order.StartDate);
            dbCommand.AddParameter("@FinishDate", order.FinishDate);
            dbCommand.AddParameter("@ModifyTime", order.ModifyTime);

        }

        public async Task<List<Order>> GetCollectionByCarIdAsync(int carId)
        {
            DbSelectQuery query = new DbSelectQuery(this.conceptName);
            query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarId", "=", $"{carId}", false));

            string queryCommand = this.databaseContext.Translate(query);

            Console.WriteLine(queryCommand);

            IDbCommand command = this.databaseContext.GetCommand(queryCommand);

            List<Order> collection = await this.databaseContext.ExecuteReaderAsync<Order>(command);

            return collection;
        }

        public async Task<Order> GetByCarIdAndStartDate(int carId, DateTime startDate)
        {
            DbSelectQuery query = new DbSelectQuery(this.conceptName);
            query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CarId", "=", $"{carId}", true));
            query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "StartDate", "=", $"'{startDate.ToString("s")}'", false));

            string queryCommand = this.databaseContext.Translate(query);

            //Console.WriteLine(queryCommand);

            IDbCommand command = this.databaseContext.GetCommand(queryCommand);

            List<Order> collection = await this.databaseContext.ExecuteReaderAsync<Order>(command);

            if (collection.Count == 0)
            {
                return null;
            }

            return collection[0];
        }
    }
}