using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.WorkRecommendation.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation.Register
{
	public class RegisterWorkRecommendationCommandHandler : WorkRecommendationCommandHandlerBase<RegisterWorkRecommendationCommand, RegisterWorkRecommendationCommandResult>
	{
		private IWorkRecommendationValidator workRecommendationValidator;
		
		public RegisterWorkRecommendationCommandHandler(IWorkRecommendationRepository workRecommendationRepository , ICarInspectionFindingRepository carInspectionFindingRepository, IWorkRepository workRepository) : base(workRecommendationRepository)
		{
			this.workRecommendationValidator = new WorkRecommendationValidator(workRecommendationRepository , carInspectionFindingRepository, workRepository);
		}
		
		public override async Task<RegisterWorkRecommendationCommandResult> Handle(RegisterWorkRecommendationCommand command)
		{
			Domain.WorkRecommendation.WorkRecommendation workRecommendation = new Domain.WorkRecommendation.WorkRecommendation(command.CarInspectionFindingId,
			command.Description,
			command.WorkRecommendationPriority,
			command.EstimatedCost,
			command.EstimatedHours,
			command.EstimatedStartDateTime,
			command.IsSafetyCritical,
			this.workRecommendationValidator);
			
			await repository.AddAsync(workRecommendation);
			
			workRecommendation.CommitCreation(workRecommendation.Id);
			
			await this.PublishEvents(workRecommendation.Events);
			
			Domain.WorkRecommendation.WorkRecommendation existingWorkRecommendation = await repository.GetByIdAsync(workRecommendation.Id, false);
			
			await this.PublishEvents(workRecommendation.Events);
			
			return new RegisterWorkRecommendationCommandResult(existingWorkRecommendation.Id,
			existingWorkRecommendation.ModifyTime,
			existingWorkRecommendation.CarInspectionFindingId,
			existingWorkRecommendation.Description,
			existingWorkRecommendation.WorkRecommendationPriority,
			existingWorkRecommendation.EstimatedCost,
			existingWorkRecommendation.EstimatedHours,
			existingWorkRecommendation.EstimatedStartDateTime,
			existingWorkRecommendation.IsSafetyCritical);
		}
		
	}
}

