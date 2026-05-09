using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location.Modify;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Location
{
    public class ModifyLocationCommandHandlerTester : ModifyLocationCommandHandlerTesterBase<ModifyLocationCommand>
    {
        protected override ModifyLocationCommand BuildCommand(int locationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
           return new ModifyLocationCommand(connectionInfo, locationId, "name", "description", "Address", modifyTime);
        }
    }
}
