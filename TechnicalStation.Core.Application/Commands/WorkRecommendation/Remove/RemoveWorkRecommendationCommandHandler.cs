using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.WorkRecommendation.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Remove
{
	public class RemoveWorkRecommendationCommandHandler : WorkRecommendationCommandHandlerBase<RemoveWorkRecommendationCommand>
	{
	
		public RemoveWorkRecommendationCommandHandler(IWorkRecommendationRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveWorkRecommendationCommand command)
		{
			int workRecommendationId = command.WorkRecommendationId;
			
			Domain.WorkRecommendation.WorkRecommendation workRecommendationToRemove = await this.checkIfExists.Execute(workRecommendationId);
			workRecommendationToRemove.DeleteWorkRecommendation();
			
			await repository.DeleteAsync(workRecommendationId);
			
			await this.PublishEvents(workRecommendationToRemove.Events);
		}
	}
}

