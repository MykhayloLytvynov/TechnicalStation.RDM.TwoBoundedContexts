using MySqlX.XDevAPI.Common;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.PartReservation.Register;
using TechnicalStation.Core.Application.Commands.PartReservation.Remove;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;
using TechnicalStation.Core.IntegrationTests.CommandBus.Order;
using TechnicalStation.Core.IntegrationTests.CommandBus.Work;
using TechnicalStation.Core.IntegrationTests.CommandBus.Worker;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartReservation
{
    public class RegisterPartReservationCommandHandlerTester : CommandHandlerTesterBase<RegisterPartReservationCommand>
    {
        public RegisterWorkCommandHandlerTester registerWorkCommandHandlerTester = new RegisterWorkCommandHandlerTester();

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
            int workId = registerWorkResult.WorkId;
            this.CheckNotifications(1);

            var registerPartReservationCommandResult =  await this.Run(stockLevelId, partId, workId, workerId, quantity);
            int partReservationId = registerPartReservationCommandResult.Id;
            this.CheckNotifications(1);

            await this.RunAfterRegister(stockLevelId,
                partId,
                workId,
                partReservationId,
                workerId,
                quantity,
                100m,
                registerPartReservationCommandResult.ModifyTime);

            await this.RunCompensation(partReservationId);

            await registerWorkCommandHandlerTester.RunCompensation(orderId, workId);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }

        protected virtual async Task RunAfterRegister(int stockLevelId, int partId, int workId, int partReservationId,
            int workerId, int quantity, decimal unitCost, DateTime modifyTime)
        {
            
        }

        public async Task RunCompensation(int stockLevelId)
        {
            var compensationCommand = this.BuildCompensationCommand(stockLevelId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterPartReservationCommandResult> Run(int stockLevelId, int partId, int workId, int workerId, int quantity)
        {
            var command = this.BuildCommand(stockLevelId, partId, workId, workerId, quantity);
            var result = await TestingContext.commandBus.DispatchAsync<RegisterPartReservationCommand, RegisterPartReservationCommandResult>(command);
            return result;
        }

        private RegisterPartReservationCommand BuildCommand(int stockLevelId, int partId, int workId, int workerId, int quantity)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterPartReservationCommand(connectionInfo, stockLevelId, partId, workId, quantity, 
                DateTime.Now, DateTime.Now.AddDays(7), workerId, "Description");

            return command;
        }

        public RemovePartReservationCommand BuildCompensationCommand(int partReservationId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemovePartReservationCommand(connectionInfo, partReservationId);

            return command;
        }
    }
}
