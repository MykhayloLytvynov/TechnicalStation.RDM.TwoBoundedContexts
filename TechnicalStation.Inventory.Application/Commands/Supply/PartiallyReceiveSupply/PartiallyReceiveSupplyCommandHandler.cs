using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.PartiallyReceiveSupply
{
	public class PartiallyReceiveSupplyCommandHandler : SupplyCommandHandlerBase<PartiallyReceiveSupplyCommand>
	{
		private ISupplyValidator supplyValidator;
		private ISupplyRepository supplyRepository;
		
		public PartiallyReceiveSupplyCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyRepository = supplyRepository;
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task Handle(PartiallyReceiveSupplyCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply existedSupply = await repository.GetByIdAsync(supplyId);
			
			existedSupply.PartiallyReceiveSupply(command.ActualDeliveryDate, command.ModifyTime, this.supplyValidator);
			
			await this.supplyRepository.PartiallyReceiveSupplyAsync(command.SupplyId, command.ActualDeliveryDate);
			
			await this.PublishEvents(existedSupply.Events);
			
			repository.Free(supplyId);
		}
		
	}
}

