using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.Customer.Base
{
    public abstract class CustomerCommandHandlerBase<TCommand> : 
        CommandHandlerBase<TCommand, Domain.Customer.Customer> where TCommand : ICommand
    {
        public CustomerCommandHandlerBase(ICustomerRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfCustomerExistsActivity(repository);
        }
    }

    public abstract class CustomerCommandHandlerBase<TCommand, TResult> :
        CommandHandlerBase<TCommand, TResult, Domain.Customer.Customer> where TCommand : ICommand
    {
        public CustomerCommandHandlerBase(ICustomerRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfCustomerExistsActivity(repository);
        }
    }
}
