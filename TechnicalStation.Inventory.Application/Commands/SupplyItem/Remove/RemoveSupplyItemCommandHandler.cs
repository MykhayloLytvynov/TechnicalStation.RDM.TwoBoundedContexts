using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Remove
{
	public class RemoveSupplyItemCommandHandler : SupplyCommandHandlerBase<RemoveSupplyItemCommand>
	{
		private ISupplyItemRepository supplyItemRepository;
		private ISupplyItemValidator removeSupplyItemValidator;
		
		public RemoveSupplyItemCommandHandler(ISupplyRepository repository, ISupplyItemRepository supplyItemRepository , IPartRepository partRepository) : base(repository)
		{
			this.supplyItemRepository = supplyItemRepository;
			this.removeSupplyItemValidator = new SupplyItemValidator(supplyItemRepository, repository , partRepository);
		}
		
		public async override Task Handle(RemoveSupplyItemCommand command)
		{
			int supplyItemId = command.SupplyItemId;
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply supply = await this.repository.GetByIdAsync(supplyId);
			
			supply.RemoveSupplyItem(supplyItemId, removeSupplyItemValidator);
			
			await supplyItemRepository.DeleteAsync(supplyItemId);
			
			await this.PublishEvents(supply.Events);
			
			this.repository.Free(supplyId);
		}
	}
}

