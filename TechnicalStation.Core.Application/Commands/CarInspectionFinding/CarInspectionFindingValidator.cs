using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.CarInspectionTask;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding
{
	public class CarInspectionFindingValidator : ICarInspectionFindingValidator
	{
		private CheckIfCarInspectionFindingExistsActivity checkIfCarInspectionFindingExistsActivity;
		private CheckIfCarInspectionTaskExistsActivity checkIfCarInspectionTaskExistsActivity;
		
		
		public CarInspectionFindingValidator(ICarInspectionFindingRepository carInspectionFindingRepository , ICarInspectionTaskRepository carInspectionTaskRepository)
		{
			this.checkIfCarInspectionFindingExistsActivity = new CheckIfCarInspectionFindingExistsActivity(carInspectionFindingRepository);
			this.checkIfCarInspectionTaskExistsActivity = new CheckIfCarInspectionTaskExistsActivity(carInspectionTaskRepository);
			
		}
		
		public async Task Validate(Domain.CarInspectionFinding.CarInspectionFinding carInspectionFinding)
		{
			await this.checkIfCarInspectionTaskExistsActivity.Execute(carInspectionFinding.CarInspectionTaskId);
			
			await this.checkIfCarInspectionFindingExistsActivity.Execute(carInspectionFinding, true);
		}
	}
}

