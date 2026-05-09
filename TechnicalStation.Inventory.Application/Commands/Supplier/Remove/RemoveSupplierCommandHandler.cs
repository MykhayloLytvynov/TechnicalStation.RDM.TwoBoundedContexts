using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supplier.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Supplier.Remove
{
	public class RemoveSupplierCommandHandler : SupplierCommandHandlerBase<RemoveSupplierCommand>
	{
	
		public RemoveSupplierCommandHandler(ISupplierRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveSupplierCommand command)
		{
			int supplierId = command.SupplierId;
			
			Domain.Supplier.Supplier supplierToRemove = await this.checkIfExists.Execute(supplierId);
			supplierToRemove.DeleteSupplier();
			
			await repository.DeleteAsync(supplierId);
			
			await this.PublishEvents(supplierToRemove.Events);
		}
	}
}

