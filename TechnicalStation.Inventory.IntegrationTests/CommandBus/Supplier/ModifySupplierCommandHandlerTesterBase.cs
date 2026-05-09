using Common.Application.Configuration.Commands;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier
{
    public abstract class ModifySupplierCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        RegisterSupplierCommandHandlerTester registerSupplierCommandHandlerTester = new RegisterSupplierCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerSupplierResult = await registerSupplierCommandHandlerTester.Run();
            this.CheckNotifications(1);
            int supplierId = registerSupplierResult.Id;

            await this.Run(supplierId, registerSupplierResult.ModifyTime);

            // Compensation
            await registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public virtual async Task Run(int supplierId, DateTime timeStamp)
        {
            await this.BeforeRun(supplierId, timeStamp);

            var command = this.BuildCommand(supplierId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int supplierId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int supplierId, DateTime modifyTime);
    }
}
