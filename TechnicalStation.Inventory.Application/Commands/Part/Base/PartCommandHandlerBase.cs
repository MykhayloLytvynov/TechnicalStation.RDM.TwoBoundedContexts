using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Part.Base
{
	public abstract class PartCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.Part.Part> where TCommand : ICommand
	{
		public PartCommandHandlerBase(IPartRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartExistsActivity(repository);
		}
	}
	
	public abstract class PartCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.Part.Part> where TCommand : ICommand
	{
		public PartCommandHandlerBase(IPartRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartExistsActivity(repository);
		}
	}
}

