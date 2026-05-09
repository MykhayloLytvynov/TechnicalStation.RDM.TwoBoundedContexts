using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Car;

namespace TechnicalStation.Core.Application.Commands.Car
{
    public class CarValidator : ICarValidator
    {
        private CheckIfCarExistsActivity checkIfCarExistsActivity;

        public CarValidator(ICarRepository carRepository)
        {
            this.checkIfCarExistsActivity = new CheckIfCarExistsActivity(carRepository);
        }

        public async Task Validate(Domain.Car.Car car)
        {
            await this.checkIfCarExistsActivity.Execute(car, true);
        }
    }
}
