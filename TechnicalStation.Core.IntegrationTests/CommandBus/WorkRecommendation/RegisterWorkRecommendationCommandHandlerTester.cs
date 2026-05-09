using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Remove;
using TechnicalStation.Core.Application.Commands.WorkRecommendation.Register;
using TechnicalStation.Core.Domain.WorkRecommendation;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionFinding;
using TechnicalStation.Core.IntegrationTests.CommandBus.CarInspectionTask;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.WorkRecommendation
{
    [TestFixture]
    public class RegisterWorkRecommendationCommandHandlerTester : CommandHandlerTesterBase<RegisterWorkRecommendationCommand>
    {
        private RegisterCarInspectionFindingCommandHandlerTester registerCarInspectionFindingCommandHandlerTester = 
                                                                new RegisterCarInspectionFindingCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCarInspectionTaskCommandHandlerTester registerCarInspectionTaskCommandHandlerTester =
                registerCarInspectionFindingCommandHandlerTester.registerCarInspectionTaskCommandHandlerTester;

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

            var registerCarInspectionFindingResult = await registerCarInspectionFindingCommandHandlerTester.Run(carInspectionTaskId);
            this.CheckNotifications(1);
            int carInspectionFindingId = registerCarInspectionFindingResult.Id;

            var result = await this.Run(carInspectionFindingId);
            this.CheckNotifications(1);
            int id = result.Id;

            // Compensation
            await this.RunCompensation(id);

            await registerCarInspectionFindingCommandHandlerTester.RunCompensation(carInspectionTaskId, carInspectionFindingId);

            await registerCarInspectionTaskCommandHandlerTester.RunCompensation(carInspectionTaskId);

            await registerCarInspectionTaskCommandHandlerTester.registerWorkerCommandHandlerTester.RunCompensation(workerId);

            await registerCarInspectionTaskCommandHandlerTester.registerCarInspectionCommandHandlerTester.RunCompensation(carInspectionId);

            await registerCarInspectionTaskCommandHandlerTester.registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        public async Task<RegisterWorkRecommendationCommandResult> Run(int carInspectionFindingId)
        {
            var command = this.BuildCommand(carInspectionFindingId);
            var result = await TestingContext.commandBus
                .DispatchAsync<RegisterWorkRecommendationCommand, RegisterWorkRecommendationCommandResult>(command);
            return result;
        }

        public RegisterWorkRecommendationCommand BuildCommand(int carInspectionFindingId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterWorkRecommendationCommand(connectionInfo,
                carInspectionFindingId,
                "Description",
                WorkRecommendationPriority.SafetyCritical, 
                120m, 
                12m, 
                DateTime.Now.AddDays(2), 
                true);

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
