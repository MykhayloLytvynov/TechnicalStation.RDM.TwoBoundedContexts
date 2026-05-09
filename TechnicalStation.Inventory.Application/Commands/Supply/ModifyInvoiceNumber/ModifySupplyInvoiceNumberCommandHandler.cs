using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ModifyInvoiceNumber
{
	public class ModifySupplyInvoiceNumberCommandHandler : SupplyCommandHandlerBase<ModifySupplyInvoiceNumberCommand>
	{
		private ISupplyValidator supplyValidator;
		private ISupplyRepository supplyRepository;
		
		public ModifySupplyInvoiceNumberCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyRepository = supplyRepository;
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task Handle(ModifySupplyInvoiceNumberCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply existedSupply = await repository.GetByIdAsync(supplyId);
			
			existedSupply.UpdateSupplyInvoiceNumber(command.InvoiceNumber, command.ModifyTime, this.supplyValidator);
			
			await this.supplyRepository.UpdateSupplyInvoiceNumberAsync(command.SupplyId, command.InvoiceNumber);
			
			await this.PublishEvents(existedSupply.Events);
			
			repository.Free(supplyId);
		}
		
	}
}

