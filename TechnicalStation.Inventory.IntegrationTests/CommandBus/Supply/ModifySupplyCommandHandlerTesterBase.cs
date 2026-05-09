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
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply
{
    public abstract class ModifySupplyCommandHandlerTesterBase<TCommand> : CommandHandlerTesterBase<TCommand> where TCommand : CommandBase
    {
        private RegisterSupplierCommandHandlerTester registerSupplierCommandHandlerTester = new RegisterSupplierCommandHandlerTester();
        RegisterSupplyCommandHandlerTester registerSupplyCommandHandlerTester = new RegisterSupplyCommandHandlerTester();

        [Test]
        public async Task Handle()
        {
            var registerSupplierCommandResult = await this.registerSupplierCommandHandlerTester.Run();
            int supplierId = registerSupplierCommandResult.Id;
            this.CheckNotifications(1);

            var registerSupplyResult = await registerSupplyCommandHandlerTester.Run(supplierId);
            this.CheckNotifications(1);
            int supplyId = registerSupplyResult.Id;

            await this.Run(supplyId, supplierId, registerSupplyResult.ModifyTime);

            // Compensation
            await registerSupplyCommandHandlerTester.RunCompensation(supplyId);

            await this.registerSupplierCommandHandlerTester.RunCompensation(supplierId);
        }

        public virtual async Task Run(int supplyId, int supplierId, DateTime timeStamp)
        {
            await this.BeforeRun(supplyId, supplierId, timeStamp);

            var command = this.BuildCommand(supplyId, supplierId, timeStamp);
            await TestingContext.commandBus.DispatchAsync(command);
            this.CheckNotifications(1);
        }

        public virtual async Task BeforeRun(int supplyId, int supplierId, DateTime modifyTime)
        {

        }

        protected abstract TCommand BuildCommand(int supplyId, int supplierId, DateTime modifyTime);
    }
}
