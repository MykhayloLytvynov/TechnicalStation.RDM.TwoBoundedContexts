// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Work.cs" company="DNU">
//   DNU
// </copyright>
// <summary>
//   Defines the Work type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using Common.Application.Contract.Dal;

namespace TechnicalStation.Core.DAL.Contract
{
    using System.Threading.Tasks;
    using TechnicalStation.Core.Domain.Work;

    public interface IWorkRepository : IRepository<Work>
    {
        Task<List<Work>> GetCollectionByWorkerId(int workerId);

        Task<Work> GetByDescriptionAndOrderId(int workOrderId, string workDescription);

        Task<List<Work>> GetCollectionByOrderId(int orderId);
    }	
}