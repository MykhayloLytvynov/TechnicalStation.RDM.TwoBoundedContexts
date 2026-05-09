using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Work.Modify;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;
using TechnicalStation.Core.IntegrationTests.CommandBus.Worker;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Work
{
    public class ModifyWorkCommandHandlerTester : CommandHandlerTesterBase<ModifyWorkCommand>
    {
        public RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();
        public RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester = new RegisterWorkerCommandHandlerTester();
        public RegisterWorkCommandHandlerTester registerWorkCommandHandlerTester = new RegisterWorkCommandHandlerTester();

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

            var registerWorkResult = await registerWorkCommandHandlerTester.Run(orderId, workerId);
            this.CheckNotifications(1);

            await this.Run(orderId, workerId, registerWorkResult.WorkId, registerWorkResult.TimeStamp);

            // Compensation
            await registerWorkCommandHandlerTester.RunCompensation(orderId, registerWorkResult.WorkId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task Run(int orderId, int workerId, int workId, DateTime timeStamp)
        {
            var command = this.BuildCommand(orderId, workerId, workId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyWorkCommand BuildCommand(int orderId, int workerId, int workId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyWorkCommand(connectionInfo,
                workId,
                orderId,
                workerId,
                DateTime.Now.AddDays(1),
                DateTime.Now.AddDays(3),
                300,
                200,
                120,
                "Description",
                "Notes",
                timeStamp);

            return command;
        }
    }
}
