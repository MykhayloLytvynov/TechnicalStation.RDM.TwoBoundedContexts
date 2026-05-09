using Common.Application.Contract.Dal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Order.Base;
using TechnicalStation.Core.Application.Commands.Order.Register;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Order;

namespace TechnicalStation.Core.Application.Commands.Order.Modify
{
    public class ModifyOrderCommandHandler : OrderCommandHandlerBase<ModifyOrderCommand>
    {
        private IOrderValidator orderValidator;

        public ModifyOrderCommandHandler(IOrderRepository repository, ICustomerRepository customerRepository, ICarRepository carRepository) : base(repository)
        {
            this.orderValidator = new OrderValidator(repository, carRepository, customerRepository);
        }

        public override async Task Handle(ModifyOrderCommand command)
        {
            Domain.Order.Order existedOrder = await repository.GetByIdAsync(command.OrderId);

            existedOrder.UpdateOrder(command.CustomerId, command.CarId, command.StartDate,
                command.FinishDate, command.TimeStamp, orderValidator);

            await repository.UpdateAsync(existedOrder);

            await this.PublishEvents(existedOrder.Events);

            repository.Free(command.OrderId);
        }
    }
}
