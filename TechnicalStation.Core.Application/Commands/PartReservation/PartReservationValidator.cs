using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation
{
	public class PartReservationValidator : IPartReservationValidator
	{
		private CheckIfPartReservationExistsActivity checkIfPartReservationExistsActivity;
		private CheckIfWorkExistsActivity checkIfWorkExistsActivity;
		private CheckIfWorkerExistsActivity checkIfWorkerExistsActivity;
		
		
		public PartReservationValidator(IPartReservationRepository partReservationRepository , IWorkRepository workRepository, IWorkerRepository workerRepository)
		{
			this.checkIfPartReservationExistsActivity = new CheckIfPartReservationExistsActivity(partReservationRepository);
			this.checkIfWorkExistsActivity = new CheckIfWorkExistsActivity(workRepository);
			this.checkIfWorkerExistsActivity = new CheckIfWorkerExistsActivity(workerRepository);
			
		}
		
		public async Task Validate(Domain.PartReservation.PartReservation partReservation)
		{
			await this.checkIfWorkExistsActivity.Execute(partReservation.WorkId);
			await this.checkIfWorkerExistsActivity.Execute(partReservation.WorkerId);
			
			if(partReservation.Id == 0)
			{
				await this.checkIfPartReservationExistsActivity.Execute(partReservation, true);
			}
		}
	}
}

