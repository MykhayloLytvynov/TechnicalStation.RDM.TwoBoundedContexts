using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part
{
	public class PartValidator : IPartValidator
	{
		private CheckIfPartExistsActivity checkIfPartExistsActivity;
		
		
		public PartValidator(IPartRepository partRepository )
		{
			this.checkIfPartExistsActivity = new CheckIfPartExistsActivity(partRepository);
			
		}
		
		public async Task Validate(Domain.Part.Part part)
		{
            await this.checkIfPartExistsActivity.Execute(part, true);
        }
	}
}

