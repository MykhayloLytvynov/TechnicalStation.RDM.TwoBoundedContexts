using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Register
{
	public class RegisterInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<RegisterInventoryTransactionCommand, RegisterInventoryTransactionCommandResult>
	{
		private IInventoryTransactionValidator inventoryTransactionValidator;
		
		public RegisterInventoryTransactionCommandHandler(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository) : base(inventoryTransactionRepository)
		{
			this.inventoryTransactionValidator = new InventoryTransactionValidator(inventoryTransactionRepository , stockLevelRepository);
		}
		
		public override async Task<RegisterInventoryTransactionCommandResult> Handle(RegisterInventoryTransactionCommand command)
		{
			Domain.InventoryTransaction.InventoryTransaction inventoryTransaction = new Domain.InventoryTransaction.InventoryTransaction(command.TransactionType,
			command.ReversedTransactionId,
			command.StockLevelId,
			command.Quantity,
			command.WorkId,
			command.TransactionDate,
			command.UnitCost,
			command.Notes,
			command.WorkerId,
			this.inventoryTransactionValidator);
			
			await repository.AddAsync(inventoryTransaction);
			
			inventoryTransaction.CommitCreation(inventoryTransaction.Id);
			
			await this.PublishEvents(inventoryTransaction.Events);
			
			Domain.InventoryTransaction.InventoryTransaction existingInventoryTransaction = await repository.GetByIdAsync(inventoryTransaction.Id, false);
			
			await this.PublishEvents(inventoryTransaction.Events);
			
			return new RegisterInventoryTransactionCommandResult(existingInventoryTransaction.Id,
			existingInventoryTransaction.ModifyTime);
		}
		
	}
}

