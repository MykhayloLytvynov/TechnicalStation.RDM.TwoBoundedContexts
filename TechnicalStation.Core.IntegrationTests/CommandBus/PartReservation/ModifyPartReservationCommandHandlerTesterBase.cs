using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;
using TechnicalStation.Core.IntegrationTests.CommandBus.Work;
using TechnicalStation.Core.IntegrationTests.CommandBus.Worker;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartReservation
{
    public abstract class ModifyPartReservationCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        public RegisterWorkCommandHandlerTester registerWorkCommandHandlerTester = new RegisterWorkCommandHandlerTester();
        public RegisterPartReservationCommandHandlerTester registerPartReservationCommandHandlerTester = new RegisterPartReservationCommandHandlerTester();
        protected int workId;

        [Test]
        public async Task Handle()
        {
            int stockLevelId = 1;
            int partId = 1;
            int quantity = 10;

            RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = registerWorkCommandHandlerTester.registerOrderCommandHandlerTester;
            RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester = registerWorkCommandHandlerTester.registerWorkerCommandHandlerTester;

            RegisterCarCommandHandlerTester registerCarCommandHandlerTester = registerOrderCommandHandlerTester.registerCarCommandHandlerTester;

            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester = registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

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

            var registerOrderCommandResult = await registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);

            int orderId = registerOrderCommandResult.OrderId;

            var registerWorkResult = await this.registerWorkCommandHandlerTester.Run(orderId, workerId);
            int firstWorkId = registerWorkResult.WorkId;
            this.CheckNotifications(1);

            var registerWorkResult2 = await this.registerWorkCommandHandlerTester.Run(orderId, workerId);
            int secondWorkId = registerWorkResult2.WorkId;
            this.CheckNotifications(1);
            this.workId = secondWorkId;

            var registerPartReservationCommandResult = await this.registerPartReservationCommandHandlerTester.Run(stockLevelId, partId, firstWorkId, workerId, quantity);
            int partReservationId = registerPartReservationCommandResult.Id;
            this.CheckNotifications(1);

            await this.Run(partReservationId, registerPartReservationCommandResult.ModifyTime);

            // Compensation
            await registerPartReservationCommandHandlerTester.RunCompensation(partReservationId);

            await registerWorkCommandHandlerTester.RunCompensation(orderId, firstWorkId);

            await registerWorkCommandHandlerTester.RunCompensation(orderId, secondWorkId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public virtual async Task Run(int partId, DateTime timeStamp)
        {
            await this.BeforeRun(partId, timeStamp);

            var command = this.BuildCommand(partId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int partId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int partId, DateTime modifyTime);
    }
}
