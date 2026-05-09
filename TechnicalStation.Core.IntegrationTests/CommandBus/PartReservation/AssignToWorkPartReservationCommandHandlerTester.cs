using TechnicalStation.Core.Application.Commands.PartReservation.AssignToWork;
using TechnicalStation.Core.Application.Commands.PartReservation.Consume;
using TechnicalStation.Core.Application.Commands.PartReservation.Release;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.PartReservation
{
    public class AssignToWorkPartReservationCommandHandlerTester : ModifyPartReservationCommandHandlerTesterBase<AssignToWorkPartReservationCommand>
    {
        protected override AssignToWorkPartReservationCommand BuildCommand(int partReservationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new AssignToWorkPartReservationCommand(connectionInfo,
                partReservationId, this.workId, modifyTime);
        }
    }

    public class ConsumePartReservationCommandHandlerTester : ModifyPartReservationCommandHandlerTesterBase<ConsumePartReservationCommand>
    {
        protected override ConsumePartReservationCommand BuildCommand(int partReservationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ConsumePartReservationCommand(connectionInfo,
                partReservationId, quantity: 1, consumedAt: DateTime.UtcNow, modifyTime);
        }
    }

    public class ReleasePartReservationCommandHandlerTester : ModifyPartReservationCommandHandlerTesterBase<ReleasePartReservationCommand>
    {
        protected override ReleasePartReservationCommand BuildCommand(int partReservationId, DateTime modifyTime)
        {
            var connectionInfo = this.GetConnectionInfo();
            return new ReleasePartReservationCommand(connectionInfo,
                partReservationId, quantity: 1, releasedAt: DateTime.UtcNow, modifyTime);
        }
    }

    //public class ExpirePartReservationCommandHandlerTester : ModifyPartReservationCommandHandlerTesterBase<ExpirePartReservationCommand>
    //{
    //    protected override MarkAsExpiredPartReservationCommand BuildCommand(int partReservationId, DateTime modifyTime)
    //    {
    //        var connectionInfo = this.GetConnectionInfo();
    //        return new ExpirePartReservationCommand(connectionInfo,
    //            partReservationId, modifyTime);
    //    }
    //}
}
