using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.Application.Contract.Dal
{
    public interface IRepositoryFactory
    {
        T Create<T>() where T : IRepositoryBase;

        Dictionary<Type, object> CreateCollection(IDatabaseContext databaseContext);

        Task ClearDataAsync();
    }
}
