using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Register
{
	public class RegisterSupplyCommandHandler : SupplyCommandHandlerBase<RegisterSupplyCommand, RegisterSupplyCommandResult>
	{
		private ISupplyValidator supplyValidator;
		
		public RegisterSupplyCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task<RegisterSupplyCommandResult> Handle(RegisterSupplyCommand command)
		{
			Domain.Supply.Supply supply = new Domain.Supply.Supply(command.SupplierId,
			command.ScheduledDeliveryDate,
			command.InvoiceNumber,
			this.supplyValidator);
			
			await repository.AddAsync(supply);
			
			supply.CommitCreation(supply.Id);
			
			await this.PublishEvents(supply.Events);
			
			Domain.Supply.Supply existingSupply = await repository.GetByIdAsync(supply.Id, false);
			
			await this.PublishEvents(supply.Events);
			
			return new RegisterSupplyCommandResult(existingSupply.Id,
			existingSupply.ModifyTime,
			existingSupply.SupplierId,
			existingSupply.ScheduledDeliveryDate);
		}
		
	}
}

