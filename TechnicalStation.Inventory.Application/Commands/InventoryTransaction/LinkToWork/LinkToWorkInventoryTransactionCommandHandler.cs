using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.LinkToWork
{
	public class LinkToWorkInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<LinkToWorkInventoryTransactionCommand>
	{
		private IInventoryTransactionValidator inventoryTransactionValidator;
		private IInventoryTransactionRepository inventoryTransactionRepository;
		
		public LinkToWorkInventoryTransactionCommandHandler(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository) : base(inventoryTransactionRepository)
		{
			this.inventoryTransactionRepository = inventoryTransactionRepository;
			this.inventoryTransactionValidator = new InventoryTransactionValidator(inventoryTransactionRepository , stockLevelRepository);
		}
		
		public override async Task Handle(LinkToWorkInventoryTransactionCommand command)
		{
			int inventoryTransactionId = command.InventoryTransactionId;
			
			Domain.InventoryTransaction.InventoryTransaction existingInventoryTransaction = await repository.GetByIdAsync(inventoryTransactionId);
			
			try
			{
				existingInventoryTransaction.LinkToWorkInventoryTransaction(command.WorkId, command.ModifyTime, this.inventoryTransactionValidator);
				
				await this.inventoryTransactionRepository.LinkToWorkInventoryTransactionAsync(command.InventoryTransactionId, command.WorkId);
				
				await this.PublishEvents(existingInventoryTransaction.Events);
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				repository.Free(inventoryTransactionId);
			}
		}
	}
}

