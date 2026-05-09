using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.WorkRecommendation;

namespace TechnicalStation.Core.Application.Commands.WorkRecommendation
{
	public class WorkRecommendationValidator : IWorkRecommendationValidator
	{
		private CheckIfWorkRecommendationExistsActivity checkIfWorkRecommendationExistsActivity;
		private CheckIfCarInspectionFindingExistsActivity checkIfCarInspectionFindingExistsActivity;
		private CheckIfWorkExistsActivity checkIfWorkExistsActivity;
		
		
		public WorkRecommendationValidator(IWorkRecommendationRepository workRecommendationRepository , ICarInspectionFindingRepository carInspectionFindingRepository, IWorkRepository workRepository)
		{
			this.checkIfWorkRecommendationExistsActivity = new CheckIfWorkRecommendationExistsActivity(workRecommendationRepository);
			this.checkIfCarInspectionFindingExistsActivity = new CheckIfCarInspectionFindingExistsActivity(carInspectionFindingRepository);
			this.checkIfWorkExistsActivity = new CheckIfWorkExistsActivity(workRepository);
			
		}
		
		public async Task Validate(Domain.WorkRecommendation.WorkRecommendation workRecommendation)
		{
			await this.checkIfCarInspectionFindingExistsActivity.Execute(workRecommendation.CarInspectionFindingId);
			await this.checkIfWorkExistsActivity.Execute(workRecommendation.WorkId.Value);
			
			await this.checkIfWorkRecommendationExistsActivity.Execute(workRecommendation, true);
		}
	}
}

