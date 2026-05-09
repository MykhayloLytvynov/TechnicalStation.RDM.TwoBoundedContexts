using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Order;

namespace TechnicalStation.Core.Application.Commands.Order
{
    public class OrderValidator : IOrderValidator
    {
        private CheckIfOrderExistsActivity checkIfOrderExistsActivity;
        private CheckIfCarExistsActivity checkIfCarExistsActivity;
        private CheckIfCustomerExistsActivity checkIfCustomerExistsActivity;

        public OrderValidator(IOrderRepository orderRepository, ICarRepository carRepository, ICustomerRepository customerRepository)
        {
            this.checkIfOrderExistsActivity = new CheckIfOrderExistsActivity(orderRepository);
            this.checkIfCarExistsActivity = new CheckIfCarExistsActivity(carRepository);
            this.checkIfCustomerExistsActivity = new CheckIfCustomerExistsActivity(customerRepository);
        }

        public async Task Validate(Domain.Order.Order order)
        {
            this.checkIfCarExistsActivity.Execute(order.CarId);
            this.checkIfCustomerExistsActivity.Execute(order.CustomerId);
            await this.checkIfOrderExistsActivity.Execute(order, true);

        }
    }
}
