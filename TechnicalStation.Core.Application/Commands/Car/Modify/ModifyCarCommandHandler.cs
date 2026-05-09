using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;

namespace TechnicalStation.Core.Application.Commands.Car.Modify
{
    public class ModifyCarCommandHandler : CustomerCommandHandlerBase<ModifyCarCommand>
    {
        private ICarValidator carValidator;
        private ICarRepository carRepository;

        public ModifyCarCommandHandler(ICustomerRepository repository, ICarRepository carRepository) : base(repository)
        {
            this.carRepository = carRepository;
            this.carValidator = new CarValidator(carRepository);
        }

        public async override Task Handle(ModifyCarCommand command)
        {
            int customerId = command.CustomerId;
            int carId = command.Id;

            Domain.Customer.Customer customer = await this.repository.GetByIdAsync(customerId);

            Domain.Car.Car car = customer.ModifyCar(carId, command.Model, command.Number, command.Producer, 
                command.Year, command.Color, command.ModifyTime, carValidator);

            await this.carRepository.UpdateAsync(car);

            await this.PublishEvents(customer.Events);

            this.repository.Free(customerId);
        }
    }
}
