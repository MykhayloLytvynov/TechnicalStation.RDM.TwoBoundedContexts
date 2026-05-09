using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Order.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Order;

namespace TechnicalStation.Core.Application.Commands.Order.Register
{
    public class RegisterOrderCommandHandler : OrderCommandHandlerBase<RegisterOrderCommand, RegisterOrderCommandResult>
    {
        private ICustomerRepository customerRepository;
        private IOrderValidator orderValidator;

        public RegisterOrderCommandHandler(IOrderRepository repository, ICustomerRepository customerRepository, ICarRepository carRepository) : base(repository)
        {
            this.customerRepository = customerRepository;
            this.orderValidator = new OrderValidator(repository, carRepository, customerRepository);
        }

        public override async Task<RegisterOrderCommandResult> Handle(RegisterOrderCommand command)
        {
            int customerId = command.CustomerId;
            int carId = command.CarId;

            Domain.Order.Order order = new Domain.Order.Order(customerId,
                carId,
                command.StartDate, orderValidator);

            await repository.AddAsync(order);

            order.CommitCreation(order.Id);

            await this.PublishEvents(order.Events);

            Domain.Order.Order existedOrder = await repository.GetByIdAsync(order.Id, false);

            return new RegisterOrderCommandResult(order.Id,order.CarId, order.StartDate, order.FinishDate, existedOrder.ModifyTime);
        }
    }
}
