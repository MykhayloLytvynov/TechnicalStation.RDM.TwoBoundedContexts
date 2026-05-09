using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Modify
{
	public class ModifySupplyCommandHandler : SupplyCommandHandlerBase<ModifySupplyCommand>
	{
		private ISupplyValidator supplyValidator;
		private ISupplyRepository supplyRepository;
		
		public ModifySupplyCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyRepository = supplyRepository;
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task Handle(ModifySupplyCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply existedSupply = await repository.GetByIdAsync(supplyId);
			
			existedSupply.UpdateSupply(command.SupplierId, command.ScheduledDeliveryDate, command.ModifyTime, this.supplyValidator);
			
			await this.supplyRepository.UpdateAsync(existedSupply);
			
			await this.PublishEvents(existedSupply.Events);
			
			repository.Free(supplyId);
		}
		
	}
}

