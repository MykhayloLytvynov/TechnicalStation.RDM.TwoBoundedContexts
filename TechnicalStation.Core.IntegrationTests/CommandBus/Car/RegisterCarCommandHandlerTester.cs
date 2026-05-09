using System.Threading.Tasks;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Car.Register;
using TechnicalStation.Core.Application.Commands.Car.Remove;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Car
{
    [TestFixture]
    public class RegisterCarCommandHandlerTester : CommandHandlerTesterBase<RegisterCarCommand>
    {
        public RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
            new RegisterCustomerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerCustomerResult = await this.registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await this.Run(customerId);
            this.CheckNotifications(1);
            await this.RunCompensation(customerId, registerCarResult.CarId);

            await this.registerCustomerCommandHandlerTester.RunCompensation(registerCustomerResult.CustomerId);
        }

        public async Task RunCompensation(int customerId, int carId)
        {
            var compensationCommand = this.BuildCompensationCommand(customerId, carId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterCarCommandResult> Run(int customerId)
        {
            var command = this.BuildCommand(customerId);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterCarCommand, RegisterCarCommandResult>(command);
            return result;
        }

        public RegisterCarCommand BuildCommand(int customerId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterCarCommand(connectionInfo,
                customerId,
                "Producer35",
                "Model35",
                "White",
                "AK 208070",
                2001);

            return command;
        }

        public RemoveCarCommand BuildCompensationCommand(int customerId, int carId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveCarCommand(connectionInfo, customerId, carId);

            return command;
        }
    }
}
