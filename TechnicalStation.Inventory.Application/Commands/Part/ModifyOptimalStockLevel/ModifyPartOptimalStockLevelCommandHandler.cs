using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.ModifyOptimalStockLevel
{
	public class ModifyPartOptimalStockLevelCommandHandler : PartCommandHandlerBase<ModifyPartOptimalStockLevelCommand>
	{
		private IPartValidator partValidator;
		private IPartRepository partRepository;
		
		public ModifyPartOptimalStockLevelCommandHandler(IPartRepository partRepository ) : base(partRepository)
		{
			this.partRepository = partRepository;
			this.partValidator = new PartValidator(partRepository );
		}
		
		public override async Task Handle(ModifyPartOptimalStockLevelCommand command)
		{
			int partId = command.PartId;
			
			Domain.Part.Part existedPart = await repository.GetByIdAsync(partId);
			
			existedPart.UpdatePartOptimalStockLevel(command.OptimalStockLevel, command.ModifyTime, this.partValidator);
			
			await this.partRepository.UpdatePartOptimalStockLevelAsync(command.PartId, command.OptimalStockLevel);
			
			await this.PublishEvents(existedPart.Events);
			
			repository.Free(partId);
		}
		
	}
}

