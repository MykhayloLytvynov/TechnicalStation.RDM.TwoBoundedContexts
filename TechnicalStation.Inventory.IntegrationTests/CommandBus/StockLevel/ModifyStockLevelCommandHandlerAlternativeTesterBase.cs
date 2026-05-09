using Common.Application.Configuration.Commands;
using Common.Domain.Rules;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Part.Register;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Base;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Context;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Location;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Part;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supply;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.SupplyItem;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.StockLevel
{
    public abstract class ModifyStockLevelCommandHandlerAlternativeTesterBase<TCommand, TException> : ModifyStockLevelCommandHandlerTesterBase<TCommand> where TCommand : CommandBase where TException: Exception
    {
        public override async Task Run(int stockLevelId, int supplyItemId, int supplyId, int partId, DateTime timeStamp)
        {
            await this.BeforeRun(stockLevelId, supplyItemId, supplyId, partId, timeStamp);

            var command = this.BuildCommand(stockLevelId, supplyItemId, supplyId, partId, timeStamp);                
            
            Assert.ThrowsAsync<TException>(async () =>
                    await TestingContext.commandBus.DispatchAsync<TCommand>(command));
        }

    }
}
