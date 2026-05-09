using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Register;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Remove;
using TechnicalStation.Core.Domain.CarInspectionFinding;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionFinding
{
    [TestFixture]
    public class RegisterCarInspectionFindingCommandHandlerTester : CommandHandlerTesterBase<RegisterCarInspectionFindingCommand>
    {
        public RegisterCarInspectionTaskCommandHandlerTester registerCarInspectionTaskCommandHandlerTester = new RegisterCarInspectionTaskCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCarCommandHandlerTester registerCarCommandHandlerTester =
                this.registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.registerCarCommandHandlerTester;

            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await this.registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);

            int orderId = registerOrderCommandResult.OrderId;

            var registerCarInspectionResult = await this.registerCarInspectionTaskCommandHandlerTester.registerCarInspectionCommandHandlerTester.Run(orderId);
            this.CheckNotifications(1);
            int carInspectionId = registerCarInspectionResult.Id;

            var registerWorkerResult = await this.registerCarInspectionTaskCommandHandlerTester.registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int workerId = registerWorkerResult.WorkerId;

            var registerCarInspectionTaskResult = await this.registerCarInspectionTaskCommandHandlerTester.Run(carInspectionId, workerId);
            this.CheckNotifications(1);
            int carInspectionTaskId = registerCarInspectionTaskResult.Id;

            var result = await this.Run(carInspectionTaskId);
            this.CheckNotifications(1);
            
            // Compensation
            await this.RunCompensation(carInspectionTaskId, result.Id);

            await this.registerCarInspectionTaskCommandHandlerTester.registerWorkerCommandHandlerTester.RunCompensation(workerId);

            await this.registerCarInspectionTaskCommandHandlerTester.registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);

            await this.registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task<RegisterCarInspectionFindingCommandResult> Run(int carInspectionTaskId)
        {
            var command = this.BuildCommand(carInspectionTaskId);
            var result = await TestingContext.commandBus
                .DispatchAsync<RegisterCarInspectionFindingCommand, RegisterCarInspectionFindingCommandResult>(command);
            return result;
        }

        public RegisterCarInspectionFindingCommand BuildCommand(int carInspectionTaskId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterCarInspectionFindingCommand(connectionInfo,
                carInspectionTaskId,
                component:"Engine",
                componentCondition:ComponentCondition.Damaged,
                notes: "Something",
                measurements:"some measurements");

            return command;
        }

        public async Task RunCompensation(int carInspectionTaskId, int carInspectionFindingId)
        {
            var compensationCommand = this.BuildCompensationCommand(carInspectionTaskId, carInspectionFindingId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public RemoveCarInspectionFindingCommand BuildCompensationCommand(int carInspectionTaskId, int carInspectionFindingId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveCarInspectionFindingCommand(connectionInfo, carInspectionFindingId, carInspectionTaskId);

            return command;
        }
    }
}
