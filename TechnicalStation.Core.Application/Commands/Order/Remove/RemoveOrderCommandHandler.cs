using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Order.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.Order.Remove
{
    public class RemoveOrderCommandHandler : OrderCommandHandlerBase<RemoveOrderCommand>
    {
        public RemoveOrderCommandHandler(IOrderRepository repository) : base(repository)
        {
        }

        public override async Task Handle(RemoveOrderCommand command)
        {
            int orderId = command.OrderId;

            Domain.Order.Order orderToRemove = await this.checkIfExists.Execute(orderId);
            orderToRemove.DeleteOrder();

            await repository.DeleteAsync(orderId);

            await this.PublishEvents(orderToRemove.Events);
        }
    }
}
