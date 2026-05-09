using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.CarInspection;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask
{
	public class CarInspectionTaskValidator : ICarInspectionTaskValidator
	{
		private CheckIfCarInspectionTaskExistsActivity checkIfCarInspectionTaskExistsActivity;
		private CheckIfCarInspectionExistsActivity checkIfCarInspectionExistsActivity;
		private CheckIfWorkerExistsActivity checkIfWorkerExistsActivity;
		
		
		public CarInspectionTaskValidator(ICarInspectionTaskRepository carInspectionTaskRepository , ICarInspectionRepository carInspectionRepository, IWorkerRepository workerRepository)
		{
			this.checkIfCarInspectionTaskExistsActivity = new CheckIfCarInspectionTaskExistsActivity(carInspectionTaskRepository);
			this.checkIfCarInspectionExistsActivity = new CheckIfCarInspectionExistsActivity(carInspectionRepository);
			this.checkIfWorkerExistsActivity = new CheckIfWorkerExistsActivity(workerRepository);
			
		}
		
		public async Task Validate(Domain.CarInspectionTask.CarInspectionTask carInspectionTask)
		{
			await this.checkIfCarInspectionExistsActivity.Execute(carInspectionTask.CarInspectionId);
			await this.checkIfWorkerExistsActivity.Execute(carInspectionTask.WorkerId);
			
			await this.checkIfCarInspectionTaskExistsActivity.Execute(carInspectionTask, true);
		}
	}
}

