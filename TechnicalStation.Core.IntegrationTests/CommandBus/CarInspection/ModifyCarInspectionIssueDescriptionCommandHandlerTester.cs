using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspection.Modify;
using TechnicalStation.Core.Application.Commands.CarInspection.ModifyIssueDescription;
using TechnicalStation.Core.Domain.CarInspection;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspection
{
    public class ModifyCarInspectionIssueDescriptionCommandHandlerTester : CommandHandlerTesterBase<ModifyCarInspectionCommand>
    {
        public RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();

        public RegisterCarInspectionCommandHandlerTester registerCarInspectionCommandHandlerTester =
            new RegisterCarInspectionCommandHandlerTester();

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

            var registerCarInspectionResult = await registerCarInspectionCommandHandlerTester.Run(orderId);
            this.CheckNotifications(1);

            int carInspectionId = registerCarInspectionResult.Id;

            await this.Run(carInspectionId, registerCarInspectionResult.ModifyTime);

            // Compensation
            await registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task Run(int carInspectionId, DateTime timeStamp)
        {
            var command = this.BuildCommand(carInspectionId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyCarInspectionIssueDescriptionCommand BuildCommand(int carInspectionId, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();
            string issueDescription = "Issue Description";
            CarInspectionType carInspectionType = CarInspectionType.Diagnostic;

            var command = new ModifyCarInspectionIssueDescriptionCommand(connectionInfo,
                carInspectionId, issueDescription, timeStamp);

            return command;
        }
    }
}
