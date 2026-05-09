using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using Common.Infrastructure.Utility;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Infrastructure.Dal.Extension;
using TechnicalStation.Inventory.Infrastructure.Dal.Repository;

namespace TechnicalStation.Inventory.Infrastructure.Dal
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private IDatabaseContextFactory databaseContextFactory;

        private Dictionary<Type, object> repositoryCollection = new Dictionary<Type, object>();

        public RepositoryFactory(IDatabaseContextFactory databaseContextFactory)
        {
            this.databaseContextFactory = databaseContextFactory;

            this.ConfigureRepositoryCollection();
        }

        protected void ConfigureRepositoryCollection()
        {
            this.repositoryCollection.Add(typeof(IInventoryTransactionRepository), new InventoryTransactionRepository(databaseContextFactory.Create(), true));
            this.repositoryCollection.Add(typeof(ILocationRepository), new LocationRepository(databaseContextFactory.Create(), true));
            this.repositoryCollection.Add(typeof(IPartRepository), new PartRepository(databaseContextFactory.Create(), true));
            this.repositoryCollection.Add(typeof(IStockLevelRepository), new StockLevelRepository(databaseContextFactory.Create(), true));
            this.repositoryCollection.Add(typeof(ISupplierRepository), new SupplierRepository(databaseContextFactory.Create(), true));
            this.repositoryCollection.Add(typeof(ISupplyItemRepository), new SupplyItemRepository(databaseContextFactory.Create()));
            this.repositoryCollection.Add(typeof(ISupplyRepository), new SupplyRepository(databaseContextFactory.Create(), true));
        }

        public T Create<T>() where T : IRepositoryBase
        {
            Type type = typeof(T);
            T repository = (T)((IRepositoryBase)this.repositoryCollection[type]).Clone();
            //repository.DatabaseContext = this.databaseContextFactory.Create();
            return repository;
        }

        public Dictionary<Type, object> CreateCollection(IDatabaseContext databaseContext)
        {
            Dictionary<Type, object> result = new Dictionary<Type, object>();

            foreach (var kvp in this.repositoryCollection)
            {
                Type type = kvp.Key;
                object repository = ((IRepositoryBase)kvp.Value).Clone();
                ((IRepositoryBase)repository).DatabaseContext = databaseContext;
                this.repositoryCollection.Add(type, repository);
            }

            return this.repositoryCollection;
        }

        public async Task ClearDataAsync()
        {
            foreach (var kvp in this.repositoryCollection)
            {
                Type type = kvp.Key;
                IRepositoryBase repository = (IRepositoryBase)kvp.Value;
                await repository.ClearAsync();
            }
        }
    }


    public class PoolOrientedRepositoryFactory : IRepositoryFactory
    {
        private IDatabaseContextFactory databaseContextFactory;

        private Dictionary<Type, IObjectPool> poolCollection = new Dictionary<Type, IObjectPool>();

        private IRepositoryFactory repositoryFactoryImplementation;

        public PoolOrientedRepositoryFactory(IDatabaseContextFactory databaseContextFactory)
        {
            this.databaseContextFactory = databaseContextFactory;

            this.ConfigureRepositoryCollection();
        }

        protected void ConfigureRepositoryCollection()
        {
            // Extension point
            // this.repositoryCollection.Add(typeof(IUserRepository), new UserRepository(this.databaseContextFactory.Create()));
            //this.poolCollection.Add(typeof(IUserRepository), new ObjectPool<UserRepository>(100));
        }

        /// <summary>
        /// Used by UoW logic
        /// </summary>
        /// <returns></returns>
        public Dictionary<Type, object> CreateCollection(IDatabaseContext databaseContext)
        {
            Dictionary<Type, object> repositoryCollection = new Dictionary<Type, object>();

            foreach (var kvp in this.poolCollection)
            {
                Type type = kvp.Key;
                object repository = kvp.Value;
                ((IRepositoryBase)repository).DatabaseContext = databaseContext;
                repositoryCollection.Add(type, repository);
            }

            return repositoryCollection;
        }

        public T Create<T>() where T : IRepositoryBase
        {
            Type type = typeof(T);
            T repository = (T)this.poolCollection[type].Get();
            repository.DatabaseContext = this.databaseContextFactory.Create();
            return repository;
        }

        public void Return<T>(T repository) where T : IRepositoryBase
        {
            Type type = typeof(T);
            repository.DatabaseContext = null;
            this.poolCollection[type].Release(repository);
            repository.DatabaseContext = this.databaseContextFactory.Create();
        }

        public async Task ClearDataAsync()
        {
            foreach (var kvp in this.poolCollection)
            {
                Type type = kvp.Key;
                IRepositoryBase repository = (IRepositoryBase)kvp.Value;
                await repository.ClearAsync();
            }
        }

    }
}
