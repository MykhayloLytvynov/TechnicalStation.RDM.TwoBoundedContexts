using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Base
{
	public abstract class SupplyItemCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.SupplyItem.SupplyItem> where TCommand : ICommand
	{
		public SupplyItemCommandHandlerBase(ISupplyItemRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplyItemExistsActivity(repository);
		}
	}
	
	public abstract class SupplyItemCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.SupplyItem.SupplyItem> where TCommand : ICommand
	{
		public SupplyItemCommandHandlerBase(ISupplyItemRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplyItemExistsActivity(repository);
		}
	}
}

