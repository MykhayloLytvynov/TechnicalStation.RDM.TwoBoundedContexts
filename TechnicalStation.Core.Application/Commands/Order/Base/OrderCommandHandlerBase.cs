using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.Order.Base
{
    public abstract class OrderCommandHandlerBase<TCommand> :
        CommandHandlerBase<TCommand, Domain.Order.Order> where TCommand : ICommand
    {
        public OrderCommandHandlerBase(IOrderRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfOrderExistsActivity(repository);
        }
    }

    public abstract class OrderCommandHandlerBase<TCommand, TResult> :
        CommandHandlerBase<TCommand, TResult, Domain.Order.Order> where TCommand : ICommand
    {
        public OrderCommandHandlerBase(IOrderRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfOrderExistsActivity(repository);
        }
    }
}
