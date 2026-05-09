using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartReservation.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Application.Contract.Inventory;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartReservation;

namespace TechnicalStation.Core.Application.Commands.PartReservation.Register
{
	public class RegisterPartReservationCommandHandler : PartReservationCommandHandlerBase<RegisterPartReservationCommand, RegisterPartReservationCommandResult>
	{
		private IPartReservationValidator partReservationValidator;
		IInventoryServiceClient inventoryServiceClient;
		
		
		public RegisterPartReservationCommandHandler(IPartReservationRepository partReservationRepository , IWorkRepository workRepository, IWorkerRepository workerRepository, IInventoryServiceClient inventoryServiceClient
		) : base(partReservationRepository)
		{
			this.partReservationValidator = new PartReservationValidator(partReservationRepository , workRepository, workerRepository);
			this.inventoryServiceClient = inventoryServiceClient;
			
		}
		
		public override async Task<RegisterPartReservationCommandResult> Handle(RegisterPartReservationCommand command)
		{
			Domain.PartReservation.PartReservation partReservation = new Domain.PartReservation.PartReservation(command.StockLevelId,
			command.PartId,
			command.WorkId,
			command.Quantity,
			command.ReservedAt,
			command.ReservedUntil,
			command.WorkerId,
			command.Description,
			this.partReservationValidator);
			
			var reserveFromStockLevelRequest = new ReserveFromStockLevelRequest(command.StockLevelId, command.WorkId, command.Quantity, command.ReservedUntil);
			
			ReservationResultDto reservationResultDto = await this.inventoryServiceClient.ReserveFromStockLevelAsync(reserveFromStockLevelRequest);
			
			if(!reservationResultDto.Success)
			{
				throw new Exception($"Inventory reservation failed: {reservationResultDto.ErrorMessage}");
			}
			
			
			await repository.AddAsync(partReservation);
			
			partReservation.CommitCreation(partReservation.Id);
			
			await this.PublishEvents(partReservation.Events);
			
			Domain.PartReservation.PartReservation existingPartReservation = await repository.GetByIdAsync(partReservation.Id, false);
			
			await this.PublishEvents(partReservation.Events);
			
			return new RegisterPartReservationCommandResult(existingPartReservation.Id,
			existingPartReservation.ModifyTime);
		}
		
	}
}

