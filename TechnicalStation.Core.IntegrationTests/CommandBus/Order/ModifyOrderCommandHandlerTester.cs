using MySqlX.XDevAPI.Common;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Car.Modify;
using TechnicalStation.Core.Application.Commands.Order.Modify;
using TechnicalStation.Core.Application.Commands.Order.Register;
using TechnicalStation.Core.Application.Commands.Worker.Register;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Car;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.Customer;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Order
{
    [TestFixture]
    public class ModifyOrderCommandHandlerTester : CommandHandlerTesterBase<ModifyOrderCommand>
    {
        private RegisterOrderCommandHandlerTester registerOrderCommandHandlerTester = new RegisterOrderCommandHandlerTester();
        public RegisterCarCommandHandlerTester registerCarCommandHandlerTester = new RegisterCarCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
                 registerCarCommandHandlerTester.registerCustomerCommandHandlerTester;

            var registerCustomerResult = await registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            int customerId = registerCustomerResult.CustomerId;

            var registerCarResult = await this.registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            int carId = registerCarResult.CarId;

            var registerOrderCommandResult = await registerOrderCommandHandlerTester.Run(customerId, carId);

            int orderId = registerOrderCommandResult.OrderId;
            this.CheckNotifications(1);

            await this.Run(customerId, orderId, carId, registerOrderCommandResult.StartDate, registerOrderCommandResult.FinishDate, registerOrderCommandResult.TimeStamp);

            await registerOrderCommandHandlerTester.RunCompensation(orderId);

            await this.registerCarCommandHandlerTester.RunCompensation(customerId, carId);

            await registerCustomerCommandHandlerTester.RunCompensation(registerCustomerResult.CustomerId);
        }


        public async Task Run(int customerId, int id, int carId, DateTime startDate, DateTime finishDate, DateTime timeStamp)
        {
            var command = this.BuildCommand(customerId, id, carId, startDate, finishDate, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyOrderCommand BuildCommand(int customerId, int id, int carId, DateTime startDate, DateTime finishDate, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();
            DateTime newStartDate = startDate.AddDays(1);
            DateTime newFinishDate = finishDate.AddDays(3);

            var command = new ModifyOrderCommand(connectionInfo,
                id,
                customerId,
                carId,
                newStartDate,
                newFinishDate,
                timeStamp);

            return command;
        }
    }
}
