using System.Threading.Tasks;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Customer.Register;
using TechnicalStation.Core.Application.Commands.Customer.Unregister;
using TechnicalStation.Core.IntegrationTests.CommandBus.Base;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Customer
{
    [TestFixture]
    public class RegisterCustomerCommandHandlerTester : CommandHandlerTesterBase<RegisterCustomerCommand>
    {
        [Test]
        public async Task Handle()
        {
            var result = await this.Run();
            this.CheckNotifications(1);

            // Compensation
            await this.RunCompensation(result.CustomerId);
        }

        public async Task RunCompensation(int customerId)
        {
            var compensationCommand = this.BuildCompensationCommand(customerId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public async Task<RegisterCustomerCommandResult> Run()
        {
            var command = this.BuildCommand();
            var result = await TestingContext.commandBus.DispatchAsync<RegisterCustomerCommand, RegisterCustomerCommandResult>(command);
            return result;
        }

        public RegisterCustomerCommand BuildCommand()
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RegisterCustomerCommand(connectionInfo, 
                "TrialCustomerFirstName35", 
                "TrialCustomerLastName", 
                  "TrialCustomerAddress",
                "0951231231");

            return command;
        }

        public UnregisterCustomerCommand BuildCompensationCommand(int id)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new UnregisterCustomerCommand(connectionInfo, id);

            return command;
        }
    }
}
