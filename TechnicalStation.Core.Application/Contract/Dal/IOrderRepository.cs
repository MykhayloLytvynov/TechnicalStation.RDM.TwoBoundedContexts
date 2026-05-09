// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Order.cs" company="DNU">
//   DNU
// </copyright>
// <summary>
//   Defines the Order type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using Common.Application.Contract.Dal;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnicalStation.Core.Domain.Order;

namespace TechnicalStation.Core.Application.Contract.Dal
{
    public interface IOrderRepository : IRepository<Order>
	{
        Task<List<Order>> GetCollectionByCarIdAsync(int carId);
        Task<Order> GetByCarIdAndStartDate(int carId, DateTime startDate);
    }	
}