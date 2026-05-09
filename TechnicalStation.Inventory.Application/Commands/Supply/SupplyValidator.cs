using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supplier;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply
{
	public class SupplyValidator : ISupplyValidator
	{
		private CheckIfSupplyExistsActivity checkIfSupplyExistsActivity;
		private CheckIfSupplierExistsActivity checkIfSupplierExistsActivity;
		
		
		public SupplyValidator(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository)
		{
			this.checkIfSupplyExistsActivity = new CheckIfSupplyExistsActivity(supplyRepository);
			this.checkIfSupplierExistsActivity = new CheckIfSupplierExistsActivity(supplierRepository);
			
		}
		
		public async Task Validate(Domain.Supply.Supply supply)
		{
			await this.checkIfSupplierExistsActivity.Execute(supply.SupplierId);
			
			await this.checkIfSupplyExistsActivity.Execute(supply, true);
		}
	}
}

