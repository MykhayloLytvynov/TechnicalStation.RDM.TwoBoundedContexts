using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem
{
	public class SupplyItemValidator : ISupplyItemValidator
	{
		private CheckIfSupplyItemExistsActivity checkIfSupplyItemExistsActivity;
		private CheckIfSupplyExistsActivity checkIfSupplyExistsActivity;
		private CheckIfPartExistsActivity checkIfPartExistsActivity;
		
		
		public SupplyItemValidator(ISupplyItemRepository supplyItemRepository , ISupplyRepository supplyRepository, IPartRepository partRepository)
		{
			this.checkIfSupplyItemExistsActivity = new CheckIfSupplyItemExistsActivity(supplyItemRepository);
			this.checkIfSupplyExistsActivity = new CheckIfSupplyExistsActivity(supplyRepository);
			this.checkIfPartExistsActivity = new CheckIfPartExistsActivity(partRepository);
			
		}
		
		public async Task Validate(Domain.SupplyItem.SupplyItem supplyItem)
		{
			await this.checkIfSupplyExistsActivity.Execute(supplyItem.SupplyId);
			await this.checkIfPartExistsActivity.Execute(supplyItem.PartId);

            if (supplyItem.Id == 0)
            {
                await this.checkIfSupplyItemExistsActivity.Execute(supplyItem, true);
            }
		}
	}
}

