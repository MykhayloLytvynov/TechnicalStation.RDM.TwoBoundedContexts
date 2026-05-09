using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.CarInspection.Base
{
	public abstract class CarInspectionCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.CarInspection.CarInspection> where TCommand : ICommand
	{
		public CarInspectionCommandHandlerBase(ICarInspectionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionExistsActivity(repository);
		}
	}
	
	public abstract class CarInspectionCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.CarInspection.CarInspection> where TCommand : ICommand
	{
		public CarInspectionCommandHandlerBase(ICarInspectionRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionExistsActivity(repository);
		}
	}
}

