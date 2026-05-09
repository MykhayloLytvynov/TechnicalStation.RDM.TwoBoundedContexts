using System;
using System.Threading.Tasks;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Order.Register;
using TechnicalStation.Core.Application.Commands.Order.Remove;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Order
{
    [TestFixture]
    public class RegisterOrderCommandHandlerTester : CommandHandlerTesterBase<RegisterOrderCommand>
    {
        public RegisterCarCommandHandlerTester registerCarCommandHandlerTester = new RegisterCarCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await this.registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await this.Run(customerId, carId);

            int orderId = registerOrderCommandResult.OrderId;
            this.CheckNotifications(1);

            await this.RunCompensation(orderId);
            
            await this.registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(registerCustomerResult.CustomerId);
        }

        public async Task RunCompensation(int orderId)
        {
            var compensationCommand = this.BuildCompensationCommand(orderId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterOrderCommandResult> Run(int customerId, int carId)
        {
            var command = this.BuildCommand(customerId, carId);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterOrderCommand, RegisterOrderCommandResult>(command);
            return result;
        }

        public RegisterOrderCommand BuildCommand(int customerId, int carId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterOrderCommand(connectionInfo,
                customerId,
                carId, 
                DateTime.Now.AddDays(-1),
                DateTime.Now.AddDays(3)
                );

            return command;
        }

        public RemoveOrderCommand BuildCompensationCommand(int orderId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveOrderCommand(connectionInfo, orderId);

            return command;
        }
    }
}
