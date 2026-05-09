using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Base
{
	public abstract class CarInspectionTaskCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.CarInspectionTask.CarInspectionTask> where TCommand : ICommand
	{
		public CarInspectionTaskCommandHandlerBase(ICarInspectionTaskRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionTaskExistsActivity(repository);
		}
	}
	
	public abstract class CarInspectionTaskCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.CarInspectionTask.CarInspectionTask> where TCommand : ICommand
	{
		public CarInspectionTaskCommandHandlerBase(ICarInspectionTaskRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfCarInspectionTaskExistsActivity(repository);
		}
	}
}

