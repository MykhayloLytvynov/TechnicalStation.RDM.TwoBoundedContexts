using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Car.Modify;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Car
{
    public class ModifyCarCommandHandlerTester : CommandHandlerTesterBase<ModifyCarCommand>
    {
        private RegisterCarCommandHandlerTester registerCarCommandHandlerTester = new RegisterCarCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerCustomerResult = 
                await registerCarCommandHandlerTester.registerCustomerCommandHandlerTester.Run();

            int customerId = registerCustomerResult.CustomerId;
            this.CheckNotifications(1);

            var result = await this.registerCarCommandHandlerTester.Run(customerId);
            this.CheckNotifications(1);

            Console.WriteLine("something");

            await this.Run(customerId, result.CarId, result.TimeStamp);

            await this.registerCarCommandHandlerTester.RunCompensation(customerId, result.CarId);

            await this.registerCarCommandHandlerTester.registerCustomerCommandHandlerTester.RunCompensation(customerId);
        }


        public async Task Run(int customerId, int id, DateTime timeStamp)
        {
            var command = this.BuildCommand(customerId, id, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyCarCommand BuildCommand(int customerId, int id, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyCarCommand(connectionInfo,
                id,
                customerId,
                "Producer_1",
                "Model_1",
                "Color_1",
                "AK 908078",
                2001,
                timeStamp);

            return command;
        }
    }
}
