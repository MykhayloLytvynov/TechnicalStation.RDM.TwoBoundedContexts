using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.PartConsumption.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Remove
{
	public class RemovePartConsumptionCommandHandler : PartConsumptionCommandHandlerBase<RemovePartConsumptionCommand>
	{
	
		public RemovePartConsumptionCommandHandler(IPartConsumptionRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemovePartConsumptionCommand command)
		{
			int partConsumptionId = command.PartConsumptionId;
			
			Domain.PartConsumption.PartConsumption partConsumptionToRemove = await this.checkIfExists.Execute(partConsumptionId);
			try
			{
				partConsumptionToRemove.DeletePartConsumption();
				
				await repository.DeleteAsync(partConsumptionId);
				
				await this.PublishEvents(partConsumptionToRemove.Events);
			}
			catch(Exception ex)
			{
				this.repository.Free(partConsumptionId);
				throw ex;
			}
		}
	}
}

