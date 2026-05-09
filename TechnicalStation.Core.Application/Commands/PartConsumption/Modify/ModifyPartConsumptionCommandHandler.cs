using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartConsumption;
using TechnicalStation.Core.Application.Commands.PartConsumption.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Modify
{
	public class ModifyPartConsumptionCommandHandler : PartConsumptionCommandHandlerBase<ModifyPartConsumptionCommand>
	{
		private IPartConsumptionValidator partConsumptionValidator;
		private IPartConsumptionRepository partConsumptionRepository;
		
		public ModifyPartConsumptionCommandHandler(IPartConsumptionRepository partConsumptionRepository , IWorkRepository workRepository, IPartReservationRepository partReservationRepository, IWorkerRepository workerRepository) : base(partConsumptionRepository)
		{
			this.partConsumptionRepository = partConsumptionRepository;
			this.partConsumptionValidator = new PartConsumptionValidator(partConsumptionRepository , workRepository, partReservationRepository, workerRepository);
		}
		
		public override async Task Handle(ModifyPartConsumptionCommand command)
		{
			int partConsumptionId = command.PartConsumptionId;
			
			Domain.PartConsumption.PartConsumption existingPartConsumption = await repository.GetByIdAsync(partConsumptionId);
			
			try
			{
				existingPartConsumption.UpdatePartConsumption(command.Notes, command.ModifyTime, this.partConsumptionValidator);
				
				await this.partConsumptionRepository.UpdateAsync(existingPartConsumption);
				
				await this.PublishEvents(existingPartConsumption.Events);
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				repository.Free(partConsumptionId);
			}
		}
	}
}

