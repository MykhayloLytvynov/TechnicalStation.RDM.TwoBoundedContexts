using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Base
{
	public abstract class PartConsumptionCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.PartConsumption.PartConsumption> where TCommand : ICommand
	{
		public PartConsumptionCommandHandlerBase(IPartConsumptionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartConsumptionExistsActivity(repository);
		}
	}
	
	public abstract class PartConsumptionCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.PartConsumption.PartConsumption> where TCommand : ICommand
	{
		public PartConsumptionCommandHandlerBase(IPartConsumptionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartConsumptionExistsActivity(repository);
		}
	}
}

