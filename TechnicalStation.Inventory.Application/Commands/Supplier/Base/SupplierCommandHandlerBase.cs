using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Base
{
	public abstract class SupplierCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.Supplier.Supplier> where TCommand : ICommand
	{
		public SupplierCommandHandlerBase(ISupplierRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplierExistsActivity(repository);
		}
	}
	
	public abstract class SupplierCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.Supplier.Supplier> where TCommand : ICommand
	{
		public SupplierCommandHandlerBase(ISupplierRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfSupplierExistsActivity(repository);
		}
	}
}

