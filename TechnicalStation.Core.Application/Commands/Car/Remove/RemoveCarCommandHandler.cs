using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Commands.Customer.Unregister;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;

namespace TechnicalStation.Core.Application.Commands.Car.Remove
{
    public class RemoveCarCommandHandler : CustomerCommandHandlerBase<RemoveCarCommand>
    {
        private ICarRepository carRepository;
        private ICarValidator removeCarValidator;

        public RemoveCarCommandHandler(ICustomerRepository repository, ICarRepository carRepository, IOrderRepository orderRepository) : base(repository)
        {
            this.carRepository = carRepository;
            this.removeCarValidator = new RemoveCarValidator(orderRepository);
        }

        public async override Task Handle(RemoveCarCommand command)
        {
            int carId = command.CarId;
            int customerId = command.CustomerId;

            Domain.Customer.Customer customer = await this.repository.GetByIdAsync(customerId);

            customer.RemoveCar(carId, removeCarValidator);

            await carRepository.DeleteAsync(carId);

            await this.PublishEvents(customer.Events);

            this.repository.Free(customerId);
        }
    }
}
