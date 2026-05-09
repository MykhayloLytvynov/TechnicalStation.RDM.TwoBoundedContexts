using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Modify
{
	public class ModifySupplyItemCommandHandler : SupplyCommandHandlerBase<ModifySupplyItemCommand>
	{
		private ISupplyItemValidator  supplyItemValidator;
		private ISupplyItemRepository supplyItemRepository;
		
		public ModifySupplyItemCommandHandler(ISupplyRepository repository, ISupplyItemRepository supplyItemRepository , IPartRepository partRepository) : base(repository)
		{
			this.supplyItemRepository = supplyItemRepository;
			this.supplyItemValidator = new SupplyItemValidator(supplyItemRepository, repository , partRepository);
		}
		
		public async override Task Handle(ModifySupplyItemCommand command)
		{
			int supplyId = command.SupplyId;
			int supplyItemId = command.Id;
			
			Domain.Supply.Supply supply = await this.repository.GetByIdAsync(supplyId);
			
			Domain.SupplyItem.SupplyItem supplyItem = supply.ModifySupplyItem(command.Id, command.SupplyId, command.PartId, command.Quantity, command.UnitCost, command.SellingPrice, command.BatchNumber,
			command.ManufactureDate, command.ExpiryDate, command.ModifyTime, supplyItemValidator);
			
			await this.supplyItemRepository.UpdateAsync(supplyItem);
			await this.PublishEvents(supply.Events);
			
			this.repository.Free(supplyId);
		}
	}
}

