using System.Collections.Generic;
using System;
using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Dal.Query;
using Common.Application.Dal;
using Common.Application.Dal.Extensions;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;

namespace TechnicalStation.Core.Infrastructure.Dal.Repository
{
    public class CarRepository : RepositoryBase<Car>, ICarRepository
    {
        public CarRepository() : base()
        {
        }

        public CarRepository(IDatabaseContext databaseContext, bool isCacheable = false) : base(databaseContext, isCacheable)
        {
        }

        protected override void AddInputParameterCollection(IDbCommand dbCommand, Car car)
        {
            dbCommand.AddParameter("@CustomerId", car.CustomerId);
            dbCommand.AddParameter("@Producer", car.Producer);
            dbCommand.AddParameter("@Model", car.Model);
            dbCommand.AddParameter("@Color", car.Color);
            dbCommand.AddParameter("@Number", car.Number);
            dbCommand.AddParameter("@Year", car.Year);
            dbCommand.AddParameter("@ModifyTime", car.ModifyTime);
        }

        public async Task<List<Car>> GetByCustomerIdAsync(int id)
        {
            DbSelectQuery query = new DbSelectQuery(this.conceptName);
            query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "CustomerId", "=", $"{id}", false));
            
            string queryCommand = this.databaseContext.Translate(query);

            Console.WriteLine(queryCommand);

            IDbCommand command = this.databaseContext.GetCommand(queryCommand);

            List<Car> collection = await this.databaseContext.ExecuteReaderAsync<Car>(command);

            return collection;
        }

        public async Task<Car> GetByNumberAsync(string number)
        {
            DbSelectQuery query = new DbSelectQuery(this.conceptName);
            query.ConditionCollection.Add(new DbQueryCondition(this.conceptName, "Number", "=", $"'{number}'", false));

            string queryCommand = this.databaseContext.Translate(query);

            Console.WriteLine(queryCommand);

            IDbCommand command = this.databaseContext.GetCommand(queryCommand);

            List<Car> collection = await this.databaseContext.ExecuteReaderAsync<Car>(command);

            if (collection.Count == 0)
            {
                return null;
            }

            return collection[0];
        }
    }
}