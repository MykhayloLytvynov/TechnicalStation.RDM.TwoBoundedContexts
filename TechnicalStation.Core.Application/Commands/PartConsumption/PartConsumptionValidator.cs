using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.PartReservation;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption
{
	public class PartConsumptionValidator : IPartConsumptionValidator
	{
		private CheckIfPartConsumptionExistsActivity checkIfPartConsumptionExistsActivity;
		private CheckIfWorkExistsActivity checkIfWorkExistsActivity;
		private CheckIfPartReservationExistsActivity checkIfPartReservationExistsActivity;
		private CheckIfWorkerExistsActivity checkIfWorkerExistsActivity;
		
		
		public PartConsumptionValidator(IPartConsumptionRepository partConsumptionRepository , IWorkRepository workRepository, IPartReservationRepository partReservationRepository, IWorkerRepository workerRepository)
		{
			this.checkIfPartConsumptionExistsActivity = new CheckIfPartConsumptionExistsActivity(partConsumptionRepository);
			this.checkIfWorkExistsActivity = new CheckIfWorkExistsActivity(workRepository);
			this.checkIfPartReservationExistsActivity = new CheckIfPartReservationExistsActivity(partReservationRepository);
			this.checkIfWorkerExistsActivity = new CheckIfWorkerExistsActivity(workerRepository);
			
		}
		
		public async Task Validate(Domain.PartConsumption.PartConsumption partConsumption)
		{
			await this.checkIfWorkExistsActivity.Execute(partConsumption.WorkId);
			await this.checkIfPartReservationExistsActivity.Execute(partConsumption.PartReservationId);
			await this.checkIfWorkerExistsActivity.Execute(partConsumption.WorkerId);
			
			if(partConsumption.Id == 0)
			{
				await this.checkIfPartConsumptionExistsActivity.Execute(partConsumption, true);
			}
		}
	}
}

