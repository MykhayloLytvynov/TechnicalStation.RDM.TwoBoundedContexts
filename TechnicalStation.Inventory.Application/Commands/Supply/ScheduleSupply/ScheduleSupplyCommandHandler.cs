using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supply;
using TechnicalStation.Inventory.Application.Commands.Supply.Base;
using TechnicalStation.Inventory.Application.Commands.Supply.Modify;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.ScheduleSupply
{
	public class ScheduleSupplyCommandHandler : SupplyCommandHandlerBase<ScheduleSupplyCommand>
	{
		private ISupplyValidator supplyValidator;
		private ISupplyRepository supplyRepository;
		
		public ScheduleSupplyCommandHandler(ISupplyRepository supplyRepository , ISupplierRepository supplierRepository) : base(supplyRepository)
		{
			this.supplyRepository = supplyRepository;
			this.supplyValidator = new SupplyValidator(supplyRepository , supplierRepository);
		}
		
		public override async Task Handle(ScheduleSupplyCommand command)
		{
			int supplyId = command.SupplyId;
			
			Domain.Supply.Supply existedSupply = await repository.GetByIdAsync(supplyId);
			
			existedSupply.ScheduleSupply(command.ScheduledDeliveryDate, command.ModifyTime, this.supplyValidator);
			
			await this.supplyRepository.ScheduleSupplyAsync(command.SupplyId, command.ScheduledDeliveryDate);
			
			await this.PublishEvents(existedSupply.Events);
			
			repository.Free(supplyId);
		}
		
	}
}

