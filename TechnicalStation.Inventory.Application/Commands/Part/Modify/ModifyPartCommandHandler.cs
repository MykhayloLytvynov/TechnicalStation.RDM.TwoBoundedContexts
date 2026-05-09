using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Modify
{
	public class ModifyPartCommandHandler : PartCommandHandlerBase<ModifyPartCommand>
	{
		private IPartValidator partValidator;
		private IPartRepository partRepository;
		
		public ModifyPartCommandHandler(IPartRepository partRepository ) : base(partRepository)
		{
			this.partRepository = partRepository;
			this.partValidator = new PartValidator(partRepository );
		}
		
		public override async Task Handle(ModifyPartCommand command)
		{
			int partId = command.PartId;
			
			Domain.Part.Part existedPart = await repository.GetByIdAsync(partId);
			
			existedPart.UpdatePart(command.Name, command.Description, command.Manufacturer, command.Category, command.ModifyTime, this.partValidator);
			
			await this.partRepository.UpdateAsync(existedPart);
			
			await this.PublishEvents(existedPart.Events);
			
			repository.Free(partId);
		}
		
	}
}

