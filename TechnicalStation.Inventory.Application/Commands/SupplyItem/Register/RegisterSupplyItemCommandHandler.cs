using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.SupplyItem.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Register
{
	public class RegisterSupplyItemCommandHandler : SupplyCommandHandlerBase<RegisterSupplyItemCommand, RegisterSupplyItemCommandResult>
	{
		private ISupplyItemValidator  supplyItemValidator;
		private ISupplyItemRepository supplyItemRepository;
		
		public RegisterSupplyItemCommandHandler(ISupplyRepository repository, ISupplyItemRepository supplyItemRepository , IPartRepository partRepository) : base(repository)
		{
			this.supplyItemRepository = supplyItemRepository;
			this.supplyItemValidator = new SupplyItemValidator(supplyItemRepository, repository , partRepository);
		}
		
		public async override Task<RegisterSupplyItemCommandResult> Handle(RegisterSupplyItemCommand command)
		{
			int supplyId = command.SupplyId;
			Domain.Supply.Supply supply = await this.repository.GetByIdAsync(supplyId, true);
			
			Domain.SupplyItem.SupplyItem supplyItem = new Domain.SupplyItem.SupplyItem(command.SupplyId, command.PartId, command.Quantity, command.UnitCost, command.SellingPrice, command.BatchNumber, command.ManufactureDate, command.ExpiryDate, supplyItemValidator);
			
			await this.supplyItemRepository.AddAsync(supplyItem);
			
			supplyItem = await this.supplyItemRepository.GetByIdAsync(supplyItem.Id);
			
			supply.AddSupplyItem(supplyItem);
			
			await this.PublishEvents(supply.Events);
			
			this.repository.Free(supplyId);
			
			return new RegisterSupplyItemCommandResult(supplyItem.Id, supplyItem.ModifyTime);
		}
	}
}

