using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.ModifyReorderThreshold
{
	public class ModifyPartReorderThresholdCommandHandler : PartCommandHandlerBase<ModifyPartReorderThresholdCommand>
	{
		private IPartValidator partValidator;
		private IPartRepository partRepository;
		
		public ModifyPartReorderThresholdCommandHandler(IPartRepository partRepository ) : base(partRepository)
		{
			this.partRepository = partRepository;
			this.partValidator = new PartValidator(partRepository );
		}
		
		public override async Task Handle(ModifyPartReorderThresholdCommand command)
		{
			int partId = command.PartId;
			
			Domain.Part.Part existedPart = await repository.GetByIdAsync(partId);
			
			existedPart.UpdatePartReorderThreshold(command.ReorderThreshold, command.ModifyTime, this.partValidator);
			
			await this.partRepository.UpdatePartReorderThresholdAsync(command.PartId, command.ReorderThreshold);
			
			await this.PublishEvents(existedPart.Events);
			
			repository.Free(partId);
		}
		
	}
}

