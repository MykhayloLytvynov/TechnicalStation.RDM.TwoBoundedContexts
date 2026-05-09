using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspection.Register;
using TechnicalStation.Core.Application.Commands.CarInspection.Remove;
using TechnicalStation.Core.Domain.CarInspection;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.CarInspection
{
    [TestFixture]
    public class RegisterCarInspectionCommandHandlerTester : CommandHandlerTesterBase<RegisterCarInspectionCommand>
    {
        public RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();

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


            var result = await this.Run(orderId);
            this.CheckNotifications(1);

            // Compensation
            await this.RunCompensation(result.Id);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task<RegisterCarInspectionCommandResult> Run(int orderId)
        {
            var command = this.BuildCommand(orderId);
            var result = await TestingContext.commandBus
                .DispatchAsync<RegisterCarInspectionCommand, RegisterCarInspectionCommandResult>(command);
            return result;
        }

        public RegisterCarInspectionCommand BuildCommand(int orderId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterCarInspectionCommand(connectionInfo, 
                orderId,
                issueDescription: "Full vehicle assessment before purchase decision",
                customerConcerns: "Customer wants to know about any hidden issues, accident history signs",
                carInspectionType: CarInspectionType.Prepurchase);

            return command;
        }

        public async Task RunCompensation(int carInspectionId)
        {
            var compensationCommand = this.BuildCompensationCommand(carInspectionId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public RemoveCarInspectionCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemoveCarInspectionCommand(connectionInfo, id);

            return command;
        }
    }
}
