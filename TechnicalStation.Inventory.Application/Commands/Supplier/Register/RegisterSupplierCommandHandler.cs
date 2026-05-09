using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supplier.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Register
{
	public class RegisterSupplierCommandHandler : SupplierCommandHandlerBase<RegisterSupplierCommand, RegisterSupplierCommandResult>
	{
		private ISupplierValidator supplierValidator;
		
		public RegisterSupplierCommandHandler(ISupplierRepository supplierRepository ) : base(supplierRepository)
		{
			this.supplierValidator = new SupplierValidator(supplierRepository );
		}
		
		public override async Task<RegisterSupplierCommandResult> Handle(RegisterSupplierCommand command)
		{
			Domain.Supplier.Supplier supplier = new Domain.Supplier.Supplier(command.Name,
			command.ContactPerson,
			command.Address,
			command.PhoneNumber,
			command.Email,
			command.Website,
			command.IsActive,
			this.supplierValidator);
			
			await repository.AddAsync(supplier);
			
			supplier.CommitCreation(supplier.Id);
			
			await this.PublishEvents(supplier.Events);
			
			Domain.Supplier.Supplier existingSupplier = await repository.GetByIdAsync(supplier.Id, false);
			
			await this.PublishEvents(supplier.Events);
			
			return new RegisterSupplierCommandResult(existingSupplier.Id, existingSupplier.ModifyTime);
		}
		
	}
}

