using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartReservation.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Remove
{
	public class RemovePartReservationCommandHandler : PartReservationCommandHandlerBase<RemovePartReservationCommand>
	{
	
		public RemovePartReservationCommandHandler(IPartReservationRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemovePartReservationCommand command)
		{
			int partReservationId = command.PartReservationId;
			
			Domain.PartReservation.PartReservation partReservationToRemove = await this.checkIfExists.Execute(partReservationId);
			try
			{
				partReservationToRemove.DeletePartReservation();
				
				await repository.DeleteAsync(partReservationId);
				
				await this.PublishEvents(partReservationToRemove.Events);
			}
			catch(Exception ex)
			{
				this.repository.Free(partReservationId);
				throw ex;
			}
		}
	}
}

