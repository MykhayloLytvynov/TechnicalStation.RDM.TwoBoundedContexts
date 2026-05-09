using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspection.Remove;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Register;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Remove;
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
    public class RegisterCarInspectionTaskCommandHandlerTester : CommandHandlerTesterBase<RegisterCarInspectionTaskCommand>
    {
        public RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();
        public RegisterCarInspectionCommandHandlerTester registerCarInspectionCommandHandlerTester = new RegisterCarInspectionCommandHandlerTester();
        public RegisterWorkerCommandHandlerTester registerWorkerCommandHandlerTester = new RegisterWorkerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCarCommandHandlerTester registerCarCommandHandlerTester =
                this.registerOrderCommandHandlerTester.registerCarCommandHandlerTester;

            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await this.registerOrderCommandHandlerTester.Run(customerId, carId);
            this.CheckNotifications(1);

            int orderId = registerOrderCommandResult.OrderId;

            var registerCarInspectionResult = await this.registerCarInspectionCommandHandlerTester.Run(orderId);
            this.CheckNotifications(1);
            int carInspectionId = registerCarInspectionResult.Id;

            var registerWorkerResult = await this.registerWorkerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int workerId = registerWorkerResult.WorkerId;

            var result = await this.Run(carInspectionId, workerId);
            this.CheckNotifications(1);

            // Compensation
            await this.RunCompensation(result.Id);

            await this.registerWorkerCommandHandlerTester.RunCompensation(workerId);

            await this.registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task<RegisterCarInspectionTaskCommandResult> Run(int carInspectionId, int workerId)
        {
            var command = this.BuildCommand(carInspectionId, workerId);
            var result = await TestingContext.commandBus
                .DispatchAsync<RegisterCarInspectionTaskCommand, RegisterCarInspectionTaskCommandResult>(command);
            return result;
        }

        public RegisterCarInspectionTaskCommand BuildCommand(int carInspectionId, int workerId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterCarInspectionTaskCommand(connectionInfo,
                carInspectionId,
                workerId,
                carSystem: "Electrical",
                carSubSystem: "Battery & Charging System",
                requiredExpertise: "ElectricalTechnician");

            return command;
        }

        public async Task RunCompensation(int carInspectionTaskId)
        {
            var compensationCommand = this.BuildCompensationCommand(carInspectionTaskId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public RemoveCarInspectionTaskCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveCarInspectionTaskCommand(connectionInfo, id);

            return command;
        }
    }
}
