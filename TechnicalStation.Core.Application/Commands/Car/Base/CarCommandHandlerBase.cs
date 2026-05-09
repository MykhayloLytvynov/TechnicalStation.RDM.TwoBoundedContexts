using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.Car.Base
{
    public abstract class CarCommandHandlerBase<TCommand> :
        CommandHandlerBase<TCommand, Domain.Car.Car> where TCommand : ICommand
    {
        public CarCommandHandlerBase(ICarRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfCarExistsActivity(repository);
        }
    }

    public abstract class CarCommandHandlerBase<TCommand, TResult> :
        CommandHandlerBase<TCommand, TResult, Domain.Car.Car> where TCommand : ICommand
    {
        public CarCommandHandlerBase(ICarRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfCarExistsActivity(repository);
        }
    }
}
