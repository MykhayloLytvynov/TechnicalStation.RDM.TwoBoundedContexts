using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Remove
{
	public class RemoveSupplyCommandHandler : SupplyCommandHandlerBase<RemoveSupplyCommand>
	{
	
		public RemoveSupplyCommandHandler(ISupplyRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveSupplyCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply supplyToRemove = await this.checkIfExists.Execute(supplyId);
			supplyToRemove.DeleteSupply();
			
			await repository.DeleteAsync(supplyId);
			
			await this.PublishEvents(supplyToRemove.Events);
		}
	}
}

