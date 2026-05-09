using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Base
{
	public abstract class WorkRecommendationCommandHandlerBase<TCommand> : CommandHandlerBase<TCommand, Domain.WorkRecommendation.WorkRecommendation> where TCommand : ICommand
	{
		public WorkRecommendationCommandHandlerBase(IWorkRecommendationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfWorkRecommendationExistsActivity(repository);
		}
	}
	
	public abstract class WorkRecommendationCommandHandlerBase<TCommand, TResult> : CommandHandlerBase<TCommand, TResult, Domain.WorkRecommendation.WorkRecommendation> where TCommand : ICommand
	{
		public WorkRecommendationCommandHandlerBase(IWorkRecommendationRepository repository) : base(repository)
		{
			checkIfExists = new CheckIfWorkRecommendationExistsActivity(repository);
		}
	}
}

