using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Car.Remove;
using TechnicalStation.Core.Application.Commands.Work.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;

namespace TechnicalStation.Core.Application.Commands.Work.Remove
{
    public class RemoveWorkCommandHandler : WorkCommandHandlerBase<RemoveWorkCommand>
    {
        private IOrderRepository orderRepository;

        public RemoveWorkCommandHandler(IOrderRepository orderRepository, IWorkRepository repository) : base(repository)
        {
            this.orderRepository = orderRepository;
        }

        public override async Task Handle(RemoveWorkCommand command)
        {
            int orderId = command.OrderId;
            int workId = command.WorkId;

            Domain.Order.Order order = await this.orderRepository.GetByIdAsync(orderId, true);

            order.RemoveWork(workId);

            await repository.DeleteAsync(workId);

            await this.PublishEvents(order.Events);

            this.orderRepository.Free(orderId);
        }
    }
}
