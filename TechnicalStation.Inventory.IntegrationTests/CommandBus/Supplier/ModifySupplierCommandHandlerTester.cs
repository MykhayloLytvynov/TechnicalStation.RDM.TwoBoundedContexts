using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Supplier.Modify;
using TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier;

namespace TechnicalStation.Inventory.IntegrationTests.CommandBus.Supplier
{
    public class ModifySupplierCommandHandlerTester : ModifySupplierCommandHandlerTesterBase<ModifySupplierCommand>
    {
        protected override ModifySupplierCommand BuildCommand(int supplierId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ModifySupplierCommand(connectionInfo, supplierId,
                "Updated Supplier Name", 
                "Updated Contact Person", modifyTime);
        }
    }
}
