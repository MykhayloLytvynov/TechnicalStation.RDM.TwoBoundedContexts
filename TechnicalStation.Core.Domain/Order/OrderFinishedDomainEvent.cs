using Common.Domain.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalStation.Core.Domain.Order
{
    public class OrderFinishedDomainEvent : DomainEventBase
    {
        private int id;
        private DateTime finishDate;

        public OrderFinishedDomainEvent(int id, DateTime finishDate)
        {
            this.id = id;
            this.finishDate = finishDate;
        }

        public int Id
        {
            get => id;
            
        }

        public DateTime FinishDate
        {
            get => finishDate;
            
        }
    }
}
