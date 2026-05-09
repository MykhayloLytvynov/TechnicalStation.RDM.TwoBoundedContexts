using TechnicalStation.Core.Application.Commands.PartConsumption.Register;
using TechnicalStation.Core.Application.Commands.PartConsumption.Remove;
using TechnicalStation.Core.Application.Commands.PartReservation.Remove;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;
using TechnicalStation.Core.IntegrationTests.CommandBus.PartReservation;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartConsumption
{
    public class RegisterPartConsumptionCommandHandlerTester : RegisterPartReservationCommandHandlerTester
    {
        protected override async Task RunAfterRegister(int stockLevelId, int partId, int workId, int partReservationId,
            int workerId, int quantity, decimal unitCost, DateTime modifyTime)
        {
            int inventoryTransactionId = 2;

            //this.RunBefore()
            RegisterPartConsumptionCommandResult result = await this.Run(stockLevelId,
                partId,
                workId,
                partReservationId,
                workerId,
                quantity,
                unitCost,
                inventoryTransactionId);

            this.CheckNotifications(1);

            await this.RunAfterPartConsumptionRegistration(result.Id, result.ModifyTime);

            await this.RunPartConsumptionCompensation(result.Id);
        }

        protected virtual async Task RunAfterPartConsumptionRegistration(int partConsumptionId, DateTime modifyTime)
        {
        }

        public async Task<RegisterPartConsumptionCommandResult> Run(int stockLevelId, int partId, int workId, int partReservationId,
            int workerId, int quantity, decimal unitCost, int inventoryTransactionId)
        {
            var command = this.BuildCommand(stockLevelId,
                partId,
                workId,
                partReservationId,
                quantity,
                workerId,
                unitCost,
                inventoryTransactionId);

            var result = await TestingContext.commandBus.DispatchAsync<RegisterPartConsumptionCommand, RegisterPartConsumptionCommandResult>(command);
            return result;
        }

        private RegisterPartConsumptionCommand BuildCommand(int stockLevelId, int partId, int workId, int partReservationId, 
              int quantity,int workerId, decimal unitCost, int inventoryTransactionId)
        {
            var connectionInfo = this.GetConnectionInfo();
            
            //ConnectionInfo connectionInfo, int stockLevelId, int partId, int workId, int partReservationId, int quantity, DateTime consumedAt, int workerId, decimal unitCost, string notes, int inventoryTransactionId
            var command = new RegisterPartConsumptionCommand(connectionInfo, 
                stockLevelId, 
                partId, 
                workId, 
                partReservationId, 
                quantity,
                DateTime.Now, 
                workerId, 
                unitCost, 
                "Description", 
                inventoryTransactionId);

            return command;
        }

        public async Task RunPartConsumptionCompensation(int stockLevelId)
        {
            var compensationCommand = this.BuildPartConsumptionCompensationCommand(stockLevelId);
            await TestingContext.commandBus.DispatchAsync(compensationCommand);
            this.CheckNotifications(1);
        }

        public RemovePartConsumptionCommand BuildPartConsumptionCompensationCommand(int partReservationId)
        {
            var connectionInfo = this.GetConnectionInfo();

            var command = new RemovePartConsumptionCommand(connectionInfo, partReservationId);

            return command;
        }
    }
}
