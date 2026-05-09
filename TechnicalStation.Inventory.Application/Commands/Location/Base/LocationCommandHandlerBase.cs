using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Location.Base
{
	public abstract class LocationCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.Location.Location> where TCommand : ICommand
	{
		public LocationCommandHandlerBase(ILocationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfLocationExistsActivity(repository);
		}
	}
	
	public abstract class LocationCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.Location.Location> where TCommand : ICommand
	{
		public LocationCommandHandlerBase(ILocationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfLocationExistsActivity(repository);
		}
	}
}

