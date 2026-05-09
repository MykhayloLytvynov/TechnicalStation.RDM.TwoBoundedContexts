using Common.Domain.Events;
using System;

namespace TechnicalStation.Core.Domain.Work
{
    public class WorkUpdatedDomainEvent : DomainEventBase
    {
        public WorkUpdatedDomainEvent(int workId, int orderId, int workerId, DateTime modifyTime)
        {
            this.WorkId = workId;
            this.OrderId = orderId;
            this.WorkerId = workerId;
            this.ModifyTime = modifyTime;
        }

        public int WorkerId { get; private set; }
        public int WorkId { get; private set; }
        public int OrderId { get; private set; }
        public DateTime ModifyTime { get; private set; }
    }
}
