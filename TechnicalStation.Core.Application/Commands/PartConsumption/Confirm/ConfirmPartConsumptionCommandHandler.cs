using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartConsumption;
using TechnicalStation.Core.Application.Commands.PartConsumption.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Confirm
{
	public class ConfirmPartConsumptionCommandHandler : PartConsumptionCommandHandlerBase<ConfirmPartConsumptionCommand>
	{
		private IPartConsumptionValidator partConsumptionValidator;
		private IPartConsumptionRepository partConsumptionRepository;
		
		public ConfirmPartConsumptionCommandHandler(IPartConsumptionRepository partConsumptionRepository , IWorkRepository workRepository, IPartReservationRepository partReservationRepository, IWorkerRepository workerRepository) : base(partConsumptionRepository)
		{
			this.partConsumptionRepository = partConsumptionRepository;
			this.partConsumptionValidator = new PartConsumptionValidator(partConsumptionRepository , workRepository, partReservationRepository, workerRepository);
		}
		
		public override async Task Handle(ConfirmPartConsumptionCommand command)
		{
			int partConsumptionId = command.PartConsumptionId;
			
			Domain.PartConsumption.PartConsumption existingPartConsumption = await repository.GetByIdAsync(partConsumptionId);
			
			try
			{
				existingPartConsumption.ConfirmPartConsumption(command.ConfirmedAt, command.InventoryTransactionId, command.ModifyTime, this.partConsumptionValidator);
				
				await this.partConsumptionRepository.ConfirmPartConsumptionAsync(command.PartConsumptionId, command.ConfirmedAt, command.InventoryTransactionId);
				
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

