// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Worker.cs" company="DNU">
//   DNU
// </copyright>
// <summary>
//   Defines the Worker type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Worker;

namespace TechnicalStation.Core.Application.Contract.Dal
{
    public interface IWorkerRepository : IRepository<Worker>
	{
        Task<Worker> GetByPhoneNumber(string workerPhoneNumber);
    }	
}