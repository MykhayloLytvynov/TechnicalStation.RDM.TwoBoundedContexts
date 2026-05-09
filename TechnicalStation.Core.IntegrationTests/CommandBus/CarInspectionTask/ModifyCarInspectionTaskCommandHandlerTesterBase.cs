using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.CarInspection;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;
using TechnicalStation.Core.IntegrationTests.CommandBus.Worker;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask
{
    [TestFixture]
    public abstract class ModifyCarInspectionTaskCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand>  where TCommand : CommandBase
    {
        [Test]
        public async Task Handle()
        {
            var registerCarCommandHandlerTester = new RegisterCarCommandHandlerTester();
            var registerCustomerCommandHandlerTester = new RegisterCustomerCommandHandlerTester();
            var registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();
            var registerCarInspectionCommandHandlerTester = new RegisterCarInspectionCommandHandlerTester();
            var registerWorkerCommandHandlerTester = new RegisterWorkerCommandHandlerTester();
            var registerCarInspectionTaskCommandHandlerTester = new RegisterCarInspectionTaskCommandHandlerTester();

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);
            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);
            int orderId = registerOrderCommandResult.OrderId;

            var registerCarInspectionResult = await registerCarInspectionCommandHandlerTester.Run(orderId);
            this.CheckNotifications(1);
            int carInspectionId = registerCarInspectionResult.Id;

            var registerWorkerResult = await registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int workerId = registerWorkerResult.WorkerId;

            var registerCarInspectionTaskResult = await registerCarInspectionTaskCommandHandlerTester.Run(carInspectionId, workerId);
            this.CheckNotifications(1);
            int carInspectionTaskId = registerCarInspectionTaskResult.Id;

            await this.Run(carInspectionTaskId, registerCarInspectionTaskResult.ModifyTime);

            // Compensation
            await registerCarInspectionTaskCommandHandlerTester.RunCompensation(carInspectionTaskId);
            await registerWorkerCommandHandlerTester.RunCompensation(workerId);
            await registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);
            await registerOrderCommandHandlerTester.RunCompensation(orderId);
            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);
            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public virtual async Task Run(int carInspectionTaskId, DateTime timeStamp)
        {
            await this.BeforeRun(carInspectionTaskId, timeStamp);

            var command = this.BuildCommand(carInspectionTaskId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }
        public virtual async Task BeforeRun(int carInspectionTaskId, DateTime timeStamp)
        {

        }

        protected abstract TCommand BuildCommand(int carInspectionTaskId, DateTime timeStamp);

    }
}
