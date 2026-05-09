using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Work.Register;
using TechnicalStation.Core.Application.Commands.Work.Remove;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;
using TechnicalStation.Core.IntegrationTests.CommandBus.Worker;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Work
{
    [TestFixture]
    public class RegisterWorkCommandHandlerTester : CommandHandlerTesterBase<RegisterWorkCommand>
    {
        public RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();
        public RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester = new RegisterWorkerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCarCommandHandlerTester registerCarCommandHandlerTester =
                this.registerOrderCommandHandlerTester.registerCarCommandHandlerTester;

            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            // Arrange
            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerWorkerResult = await registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int workerId = registerWorkerResult.WorkerId;

            var registerCarResult = await registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await this.registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);

            int orderId = registerOrderCommandResult.OrderId;

            var registerWorkResult = await this.Run(orderId, workerId);
            this.CheckNotifications(1);

            // Compensation
            await this.RunCompensation(orderId, registerWorkResult.WorkId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task RunCompensation(int orderId, int workId)
        {
            var compensationCommand = this.BuildCompensationCommand(orderId, workId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterWorkCommandResult> Run(int orderId, int workerId)
        {
            var command = this.BuildCommand(orderId, workerId);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterWorkCommand, RegisterWorkCommandResult>(command);
            return result;
        }

        public RegisterWorkCommand BuildCommand(int orderId, int workerId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterWorkCommand(connectionInfo,
                orderId,
                workerId,
                DateTime.Now.AddDays(1),
                DateTime.Now.AddDays(3),
                300,
                200,
                120,
                "Description",
                "Notes");

            return command;
        }

        public RemoveWorkCommand BuildCompensationCommand(int orderId, int workId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveWorkCommand(connectionInfo, orderId, workId);

            return command;
        }
    }
}
