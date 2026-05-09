using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Part.Remove
{
	public class RemovePartCommandHandler : PartCommandHandlerBase<RemovePartCommand>
	{
	
		public RemovePartCommandHandler(IPartRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemovePartCommand command)
		{
			int partId = command.PartId;
			
			Domain.Part.Part partToRemove = await this.checkIfExists.Execute(partId);
			partToRemove.DeletePart();
			
			await repository.DeleteAsync(partId);
			
			await this.PublishEvents(partToRemove.Events);
		}
	}
}

