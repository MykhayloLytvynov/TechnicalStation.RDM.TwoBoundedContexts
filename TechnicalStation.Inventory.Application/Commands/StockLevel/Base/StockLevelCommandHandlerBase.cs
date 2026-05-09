using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Application.Commands.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.Base
{
	public abstract class StockLevelCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.StockLevel.StockLevel> where TCommand : ICommand
	{
		public StockLevelCommandHandlerBase(IStockLevelRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfStockLevelExistsActivity(repository);
		}
	}
	
	public abstract class StockLevelCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.StockLevel.StockLevel> where TCommand : ICommand
	{
		public StockLevelCommandHandlerBase(IStockLevelRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfStockLevelExistsActivity(repository);
		}
	}
}

