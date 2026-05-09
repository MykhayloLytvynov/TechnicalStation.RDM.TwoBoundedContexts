using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Commands.Part.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Deactivate
{
	public class DeactivatePartCommandHandler : PartCommandHandlerBase<DeactivatePartCommand>
	{
		private IPartValidator partValidator;
		private IPartRepository partRepository;
		
		public DeactivatePartCommandHandler(IPartRepository partRepository ) : base(partRepository)
		{
			this.partRepository = partRepository;
			this.partValidator = new PartValidator(partRepository );
		}
		
		public override async Task Handle(DeactivatePartCommand command)
		{
			int partId = command.PartId;
			
			Domain.Part.Part existedPart = await repository.GetByIdAsync(partId);
			
			existedPart.DeactivatePart(command.ModifyTime, this.partValidator);
			
			await this.partRepository.DeactivatePartAsync(command.PartId);
			
			await this.PublishEvents(existedPart.Events);
			
			repository.Free(partId);
		}
		
	}
}

