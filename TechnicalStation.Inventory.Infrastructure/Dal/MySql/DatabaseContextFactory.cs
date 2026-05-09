using System.Collections.Generic;
using Common.Application.Contract.Dal;


namespace TechnicalStation.Inventory.Infrastructure.Dal.MySql
{
    public class DatabaseContextFactory : IDatabaseContextFactory
    {
        private string connectionString;

        public DatabaseContextFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public IDatabaseContext Create()
        {
            var databaseContext = new DatabaseContext(this.connectionString);
            databaseContext.SetExceptionsToTranslate(new List<string>()
                {"car", "customer", "order", "work", "worker", "carInspection", "carInspectionFinding", "carInspectionTask"});
            return databaseContext;
        }
    }
}
