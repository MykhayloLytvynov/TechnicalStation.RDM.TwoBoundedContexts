using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;

namespace TechnicalStation.Core.Application.Commands.Car.Register
{
    public class RegisterCarCommandHandler : CustomerCommandHandlerBase<RegisterCarCommand, RegisterCarCommandResult>
    {
        private ICarValidator carValidator;
        private ICarRepository carRepository;

        public RegisterCarCommandHandler(ICustomerRepository repository, ICarRepository carRepository) : base(repository)
        {
            this.carRepository = carRepository;
            this.carValidator = new CarValidator(carRepository);
        }

        public async override Task<RegisterCarCommandResult> Handle(RegisterCarCommand command)
        {
            int customerId = command.CustomerId;
            Domain.Customer.Customer customer = await this.repository.GetByIdAsync(customerId);
            Domain.Car.Car car = new Domain.Car.Car(customerId, command.Model, command.Number, command.Producer, command.Year, command.Color, carValidator);
            
            await this.carRepository.AddAsync(car);

            car = await this.carRepository.GetByIdAsync(car.Id);

            customer.AddCar(car);

            await this.PublishEvents(customer.Events);

            this.repository.Free(customerId);

            return new RegisterCarCommandResult(car.Id, car.ModifyTime);
        }
    }
}
