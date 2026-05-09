using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supplier;

namespace TechnicalStation.Inventory.Application.Commands.Supplier
{
	public class SupplierValidator : ISupplierValidator
	{
		private CheckIfSupplierExistsActivity checkIfSupplierExistsActivity;
		
		
		public SupplierValidator(ISupplierRepository supplierRepository )
		{
			this.checkIfSupplierExistsActivity = new CheckIfSupplierExistsActivity(supplierRepository);
			
		}
		
		public async Task Validate(Domain.Supplier.Supplier supplier)
		{
		
			await this.checkIfSupplierExistsActivity.Execute(supplier, true);
		}
	}
}

