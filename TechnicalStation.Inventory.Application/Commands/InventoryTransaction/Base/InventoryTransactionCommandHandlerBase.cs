using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base
{
	public abstract class InventoryTransactionCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.InventoryTransaction.InventoryTransaction> where TCommand : ICommand
	{
		public InventoryTransactionCommandHandlerBase(IInventoryTransactionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfInventoryTransactionExistsActivity(repository);
		}
	}
	
	public abstract class InventoryTransactionCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.InventoryTransaction.InventoryTransaction> where TCommand : ICommand
	{
		public InventoryTransactionCommandHandlerBase(IInventoryTransactionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfInventoryTransactionExistsActivity(repository);
		}
	}
}

