using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartReservation;
using TechnicalStation.Core.Application.Commands.PartReservation.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Consume
{
	public class ConsumePartReservationCommandHandler : PartReservationCommandHandlerBase<ConsumePartReservationCommand>
	{
		private IPartReservationValidator partReservationValidator;
		private IPartReservationRepository partReservationRepository;
		
		public ConsumePartReservationCommandHandler(IPartReservationRepository partReservationRepository , IWorkRepository workRepository, IWorkerRepository workerRepository) : base(partReservationRepository)
		{
			this.partReservationRepository = partReservationRepository;
			this.partReservationValidator = new PartReservationValidator(partReservationRepository , workRepository, workerRepository);
		}
		
		public override async Task Handle(ConsumePartReservationCommand command)
		{
			int partReservationId = command.PartReservationId;
			
			Domain.PartReservation.PartReservation existingPartReservation = await repository.GetByIdAsync(partReservationId);
			
			try
			{
				existingPartReservation.ConsumePartReservation(command.Quantity, command.ConsumedAt, command.ModifyTime, this.partReservationValidator);
				
				await this.partReservationRepository.ConsumePartReservationAsync(command.PartReservationId, command.Quantity, command.ConsumedAt);
				
				await this.PublishEvents(existingPartReservation.Events);
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				repository.Free(partReservationId);
			}
		}
	}
}

