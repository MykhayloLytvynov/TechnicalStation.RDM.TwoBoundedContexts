using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspection.Modify;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Modify;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Register;
using TechnicalStation.Core.Domain.CarInspection;
using TechnicalStation.Core.Domain.CarInspectionFinding;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionFinding
{
    [TestFixture]
    public class ModifyCarInspectionFindingCommandHandlerTester : CommandHandlerTesterBase<ModifyCarInspectionFindingCommand>
    {
        private RegisterCarInspectionFindingCommandHandlerTester registerCarInspectionFindingCommandHandlerTester = 
            new RegisterCarInspectionFindingCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCarInspectionTaskCommandHandlerTester registerCarInspectionTaskCommandHandlerTester =
                this.registerCarInspectionFindingCommandHandlerTester.registerCarInspectionTaskCommandHandlerTester;

            RegisterCarCommandHandlerTester registerCarCommandHandlerTester =
                registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.registerCarCommandHandlerTester;

            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);

            int orderId = registerOrderCommandResult.OrderId;

            var registerCarInspectionResult = await registerCarInspectionTaskCommandHandlerTester.registerCarInspectionCommandHandlerTester.Run(orderId);
            this.CheckNotifications(1);
            int carInspectionId = registerCarInspectionResult.Id;

            var registerWorkerResult = await registerCarInspectionTaskCommandHandlerTester.registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int workerId = registerWorkerResult.WorkerId;

            var registerCarInspectionTaskResult = await registerCarInspectionTaskCommandHandlerTester.Run(carInspectionId, workerId);
            this.CheckNotifications(1);
            int carInspectionTaskId = registerCarInspectionTaskResult.Id;

            var result = await this.registerCarInspectionFindingCommandHandlerTester.Run(carInspectionTaskId);
            this.CheckNotifications(1);

            int carInspectionFindingId = result.Id;
            DateTime timeStamp = result.ModifyTime;

            await this.Run(carInspectionFindingId,carInspectionTaskId, timeStamp);

            // Compensation
            await this.registerCarInspectionFindingCommandHandlerTester.RunCompensation(carInspectionTaskId, result.Id);

            await registerCarInspectionTaskCommandHandlerTester.registerWorkerCommandHandlerTester.RunCompensation(workerId);

            await registerCarInspectionTaskCommandHandlerTester.registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);

            await registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task Run(int carInspectionFindingId,
            int carInspectionTaskId,
            DateTime timeStamp)
        {
            var command = this.BuildCommand(carInspectionFindingId, carInspectionTaskId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyCarInspectionFindingCommand BuildCommand(int carInspectionFindingId,
            int carInspectionTaskId,
            DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyCarInspectionFindingCommand(connectionInfo,
                carInspectionFindingId,
                carInspectionTaskId,
                "Component", 
                ComponentCondition.Damaged,
                "Some notes",
                "Some measurements",
                timeStamp);

            return command;
        }
    }
}
