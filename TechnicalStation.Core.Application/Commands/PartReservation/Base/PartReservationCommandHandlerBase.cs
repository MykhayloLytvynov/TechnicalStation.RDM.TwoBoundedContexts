using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Base
{
	public abstract class PartReservationCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.PartReservation.PartReservation> where TCommand : ICommand
	{
		public PartReservationCommandHandlerBase(IPartReservationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartReservationExistsActivity(repository);
		}
	}
	
	public abstract class PartReservationCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.PartReservation.PartReservation> where TCommand : ICommand
	{
		public PartReservationCommandHandlerBase(IPartReservationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfPartReservationExistsActivity(repository);
		}
	}
}

