using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartReservation;
using TechnicalStation.Core.Application.Commands.PartReservation.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.AssignToWork
{
	public class AssignToWorkPartReservationCommandHandler : PartReservationCommandHandlerBase<AssignToWorkPartReservationCommand>
	{
		private IPartReservationValidator partReservationValidator;
		private IPartReservationRepository partReservationRepository;
		
		public AssignToWorkPartReservationCommandHandler(IPartReservationRepository partReservationRepository , IWorkRepository workRepository, IWorkerRepository workerRepository) : base(partReservationRepository)
		{
			this.partReservationRepository = partReservationRepository;
			this.partReservationValidator = new PartReservationValidator(partReservationRepository , workRepository, workerRepository);
		}
		
		public override async Task Handle(AssignToWorkPartReservationCommand command)
		{
			int partReservationId = command.PartReservationId;
			
			Domain.PartReservation.PartReservation existingPartReservation = await repository.GetByIdAsync(partReservationId);
			
			try
			{
				existingPartReservation.AssignToWorkPartReservation(command.WorkId, command.ModifyTime, this.partReservationValidator);
				
				await this.partReservationRepository.AssignToWorkPartReservationAsync(command.PartReservationId, command.WorkId);
				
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

