using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartConsumption.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Application.Contract.Inventory;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Register
{
	public class RegisterPartConsumptionCommandHandler : PartConsumptionCommandHandlerBase<RegisterPartConsumptionCommand, RegisterPartConsumptionCommandResult>
	{
		private IPartConsumptionValidator partConsumptionValidator;
		IInventoryServiceClient inventoryServiceClient;
		
		
		public RegisterPartConsumptionCommandHandler(IPartConsumptionRepository partConsumptionRepository , IWorkRepository workRepository, IPartReservationRepository partReservationRepository, IWorkerRepository workerRepository, IInventoryServiceClient inventoryServiceClient
		) : base(partConsumptionRepository)
		{
			this.partConsumptionValidator = new PartConsumptionValidator(partConsumptionRepository , workRepository, partReservationRepository, workerRepository);
			this.inventoryServiceClient = inventoryServiceClient;
			
		}
		
		public override async Task<RegisterPartConsumptionCommandResult> Handle(RegisterPartConsumptionCommand command)
		{
			Domain.PartConsumption.PartConsumption partConsumption = new Domain.PartConsumption.PartConsumption(command.StockLevelId,
			command.PartId,
			command.WorkId,
			command.PartReservationId,
			command.Quantity,
			command.WorkerId,
			command.ConsumedAt,
			command.UnitCost,
			command.Notes,
			command.InventoryTransactionId,
			this.partConsumptionValidator);
			
			var consumeFromStockLevelRequest = new ConsumeFromStockLevelRequest(command.StockLevelId, command.WorkId, command.Quantity);
			
			ConsumptionResultDto consumptionResultDto = await this.inventoryServiceClient.ConsumeFromStockLevelAsync(consumeFromStockLevelRequest);
			
			if(!consumptionResultDto.Success)
			{
				throw new Exception($"Inventory consumption failed: {consumptionResultDto.ErrorMessage}");
			}
			
			
			await repository.AddAsync(partConsumption);
			
			partConsumption.CommitCreation(partConsumption.Id);
			
			await this.PublishEvents(partConsumption.Events);
			
			Domain.PartConsumption.PartConsumption existingPartConsumption = await repository.GetByIdAsync(partConsumption.Id, false);
			
			await this.PublishEvents(partConsumption.Events);
			
			return new RegisterPartConsumptionCommandResult(existingPartConsumption.Id,
			existingPartConsumption.ModifyTime);
		}
		
	}
}

