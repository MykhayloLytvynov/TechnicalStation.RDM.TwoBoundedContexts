using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.User
{
    public class UserEnteredTheSystemDomainEvent : DomainEventBase
    {
        private readonly string ip;

        private readonly string connectionId;

        private readonly int userid;


        public UserEnteredTheSystemDomainEvent(string ip, string connectionId, int userid)
        {
            this.ip = ip;
            this.connectionId = connectionId;
            this.userid = userid;
        }

        public string Ip => ip;

        public string ConnectionId => connectionId;

        public int UserId => userid;
    }
}
