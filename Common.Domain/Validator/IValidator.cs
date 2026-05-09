using System.Threading.Tasks;
using Common.Domain.Entity;

namespace Common.Domain.Validator
{
    public interface IValidator<T> where T: EntityBase
    {
        Task Validate(T entity);
    }
}
