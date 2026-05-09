using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.Application.Contract.Dal
{
    public interface IRepositoryBase : ICloneable
    {
        IDatabaseContext DatabaseContext { get; set; }

        Task ClearAsync();
    }
}
