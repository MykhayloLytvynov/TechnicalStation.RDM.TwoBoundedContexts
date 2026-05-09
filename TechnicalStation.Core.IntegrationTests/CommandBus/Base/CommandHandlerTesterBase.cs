using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using NUnit.Framework;
using TechnicalStation.Core.Application.Commands.Customer.Register;
using TechnicalStation.Core.IntegrationTests.CommandBus.Context;

namespace TechnicalStation.Core.IntegrationTests.CommandBus.Base
{
    [TestFixture]
    public abstract class CommandHandlerTesterBase<TCommand> where TCommand:CommandBase
    {
        protected virtual void CheckNotifications(int number)
        {
            Thread.Sleep(50);

            var notificationCollection = TestingContext.GetNotifications();

            foreach (var notification in notificationCollection)
            {
                Console.WriteLine(notification);
            }

            Assert.That(notificationCollection.Count, Is.EqualTo(number));

        }

        [TearDown]
        public virtual async Task TearDown()
        {
            Thread.Sleep(50);
            TestingContext.ClearNotifications();
        }

        protected ConnectionInfo GetConnectionInfo()
        {
            return new ConnectionInfo("127.0.0.1", Guid.NewGuid().ToString());
        }
    }
}
