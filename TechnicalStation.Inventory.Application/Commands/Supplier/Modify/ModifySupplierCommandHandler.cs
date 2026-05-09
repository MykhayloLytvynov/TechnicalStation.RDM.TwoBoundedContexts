using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supplier;
using TechnicalStation.Inventory.Application.Commands.Supplier.Base;
using TechnicalStation.Inventory.Application.Commands.Supplier.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Modify
{
	public class ModifySupplierCommandHandler : SupplierCommandHandlerBase<ModifySupplierCommand>
	{
		private ISupplierValidator supplierValidator;
		private ISupplierRepository supplierRepository;
		
		public ModifySupplierCommandHandler(ISupplierRepository supplierRepository ) : base(supplierRepository)
		{
			this.supplierRepository = supplierRepository;
			this.supplierValidator = new SupplierValidator(supplierRepository );
		}
		
		public override async Task Handle(ModifySupplierCommand command)
		{
			int supplierId = command.SupplierId;
			
			Domain.Supplier.Supplier existedSupplier = await repository.GetByIdAsync(supplierId);
			
			existedSupplier.UpdateSupplier(command.Name, command.ContactPerson,command.ModifyTime, this.supplierValidator);
			
			await this.supplierRepository.UpdateAsync(existedSupplier);
			
			await this.PublishEvents(existedSupplier.Events);
			
			repository.Free(supplierId);
		}
		
	}
}

