using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ReceiveSupply
{
	public class ReceiveSupplyCommandHandler : SupplyCommandHandlerBase<ReceiveSupplyCommand>
	{
		private ISupplyValidator supplyValidator;
		private ISupplyRepository supplyRepository;
		
		public ReceiveSupplyCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyRepository = supplyRepository;
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task Handle(ReceiveSupplyCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply existedSupply = await repository.GetByIdAsync(supplyId);
			
			existedSupply.ReceiveSupply(command.ActualDeliveryDate, command.ModifyTime, this.supplyValidator);
			
			await this.supplyRepository.ReceiveSupplyAsync(command.SupplyId, command.ActualDeliveryDate);
			
			await this.PublishEvents(existedSupply.Events);
			
			repository.Free(supplyId);
		}
		
	}
}

