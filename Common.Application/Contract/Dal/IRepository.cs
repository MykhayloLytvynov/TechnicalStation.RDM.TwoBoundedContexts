using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.Application.Contract.Dal
{
    using System;
    using Common.Domain;

    public interface IRepository<T> : IRepositoryBase where T : Identifiable
    {
        /// <summary>
        /// Unlock. IdMap oriented method
        /// </summary>
        /// <param name="id"></param>
        void Free(int id);

        /// <summary>
        /// IdMap oriented methods
        /// </summary>
        Task<T> GetByIdAsync(int id, bool withLocking = true);

        Task DeleteAsync(int id);

        Task AddAsync(T element);

        Task UpdateAsync(T element);

        //Task ClearAsync();

        Task<List<T>> GetCollectionAsync();

        Task<List<T>> GetCollectionAsync(int topNumber);

        //Task<List<T>> DoQueryAsync<T>(string query, Dictionary<string, object> parameterCollection);

    }
}
