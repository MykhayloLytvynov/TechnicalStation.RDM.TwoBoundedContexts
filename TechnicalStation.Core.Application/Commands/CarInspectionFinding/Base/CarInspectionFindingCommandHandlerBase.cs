using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Base
{
	public abstract class CarInspectionFindingCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.CarInspectionFinding.CarInspectionFinding> where TCommand : ICommand
	{
		public CarInspectionFindingCommandHandlerBase(ICarInspectionFindingRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionFindingExistsActivity(repository);
		}
	}
	
	public abstract class CarInspectionFindingCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.CarInspectionFinding.CarInspectionFinding> where TCommand : ICommand
	{
		public CarInspectionFindingCommandHandlerBase(ICarInspectionFindingRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionFindingExistsActivity(repository);
		}
	}
}

