using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;
using TechnicalStation.Core.Domain.Order;

namespace TechnicalStation.Core.Application.Commands.Car.Remove
{
    public class RemoveCarValidator : ICarValidator
    {
        private IOrderRepository orderRepository;

        public RemoveCarValidator(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }

        public async Task Validate(Domain.Car.Car car)
        {
            List<Domain.Order.Order> orderCollection = await this.orderRepository.GetCollectionByCarIdAsync(car.Id);
            if (orderCollection.Count > 0)
            {
                throw new Exception($"Car: {car.Id} cannot be removed because it has: {orderCollection.Count} orders.");
            }
        }
    }
}
