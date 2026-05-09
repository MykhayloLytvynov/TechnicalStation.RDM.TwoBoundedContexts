using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Base
{
	public abstract class SupplyCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.Supply.Supply> where TCommand : ICommand
	{
		public SupplyCommandHandlerBase(ISupplyRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplyExistsActivity(repository);
		}
	}
	
	public abstract class SupplyCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.Supply.Supply> where TCommand : ICommand
	{
		public SupplyCommandHandlerBase(ISupplyRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplyExistsActivity(repository);
		}
	}
}

