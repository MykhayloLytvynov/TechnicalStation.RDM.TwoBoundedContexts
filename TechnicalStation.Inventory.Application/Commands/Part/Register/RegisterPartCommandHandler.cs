using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Register
{
	public class RegisterPartCommandHandler : PartCommandHandlerBase<RegisterPartCommand, RegisterPartCommandResult>
	{
		private IPartValidator partValidator;
		
		public RegisterPartCommandHandler(IPartRepository partRepository ) : base(partRepository)
		{
			this.partValidator = new PartValidator(partRepository );
		}
		
		public override async Task<RegisterPartCommandResult> Handle(RegisterPartCommand command)
		{
            try
            {
                Domain.Part.Part part = new Domain.Part.Part(command.Sku,
                    command.Name,
                    command.Description,
                    command.Manufacturer,
                    command.Category,
                    command.ReorderThreshold,
                    command.OptimalStockLevel,
                    command.IsActive,
                    this.partValidator);

                await repository.AddAsync(part);

                part.CommitCreation(part.Id);

                await this.PublishEvents(part.Events);

                Domain.Part.Part existingPart = await repository.GetByIdAsync(part.Id, false);

                await this.PublishEvents(part.Events);

                return new RegisterPartCommandResult(existingPart.Id, existingPart.ModifyTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
		
	}
}

