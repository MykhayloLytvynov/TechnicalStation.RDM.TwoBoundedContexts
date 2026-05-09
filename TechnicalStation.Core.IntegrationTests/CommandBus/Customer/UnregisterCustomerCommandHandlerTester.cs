using System.Threading.Tasks;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Customer.Unregister;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Customer
{
    [TestFixture]
    public class UnregisterCustomerCommandHandlerTester : CommandHandlerTesterBase<UnregisterCustomerCommand>
    {
        private RegisterCustomerCommandHandlerTester registerCustomerCommandHandlerTester =
            new RegisterCustomerCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var result = await this.registerCustomerCommandHandlerTester.Run();
            this.CheckNotifications(1);
            await this.Run(result.CustomerId);
        }

        
        public async Task Run(int id)
        {
            var command = this.BuildCommand(id);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public UnregisterCustomerCommand BuildCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new UnregisterCustomerCommand(connectionInfo, id);

            return command;
        }
    }
}
