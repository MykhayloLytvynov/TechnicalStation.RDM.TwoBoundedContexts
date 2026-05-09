using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Modify;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Customer
{
    internal class ModifyCustomerCommandHandlerTester : CommandHandlerTesterBase<ModifyCustomerCommand>
    {
        private RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
            new RegisterCustomerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var result = await this.registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);

            await this.Run(result.CustomerId, result.TimeStamp);

            await this.registerCustomerCommandHandlerTester.RunCompensation(result.CustomerId);
        }


        public async Task Run(int id, DateTime timeStamp)
        {
            var command = this.BuildCommand(id, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public ModifyCustomerCommand BuildCommand(int id, DateTime timeStamp)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new ModifyCustomerCommand(connectionInfo, 
                id,
                "TrialCustomerFirstName35",
                "TrialCustomerLastName",
                "TrialCustomerAddress",
                "0951231231", 
                timeStamp);

            return command;
        }
    }
}
