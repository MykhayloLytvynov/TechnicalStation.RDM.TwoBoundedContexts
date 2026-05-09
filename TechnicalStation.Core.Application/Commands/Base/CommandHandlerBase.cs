using Common.Application.Configuration.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Service;
using Common.Domain;
using TechnicalStation.Core.Application.Contract.Dal;
using Common.Domain.Events;
using System.Threading.Tasks;

namespace TechnicalStation.Core.Application.Commands.Base
{
    public abstract class CommandHandlerBase<TCommand, T> : ICommandHandler<TCommand> 
                                        where TCommand : ICommand where T : Identifiable
    {
        protected IRepository<T> repository;
        protected ICheckIfExistsActivity<T> checkIfExists;

        public CommandHandlerBase(IRepository<T> repository)
        {
            this.repository = repository;
        }

        protected async Task PublishEvents(IEnumerable<IDomainEvent> domainEvents)
        {
            foreach (var domainEvent in domainEvents)
            {
                await this.PublishEvent(domainEvent);
            }
        }
        protected async Task PublishEvent(IDomainEvent domainEvent)
        {
            await DomainEventDispatcher.Instance.DispatchAsync(domainEvent);
        }

        public abstract Task Handle(TCommand request);
    }

    public abstract class CommandHandlerBase<TCommand, TResult, T> : ICommandHandler<TCommand, TResult>
        where TCommand : ICommand where T : Identifiable
    {
        protected IRepository<T> repository;
        protected ICheckIfExistsActivity<T> checkIfExists;

        public CommandHandlerBase(IRepository<T> repository)
        {
            this.repository = repository;
        }

        protected async Task PublishEvents(IEnumerable<IDomainEvent> domainEvents)
        {
            foreach (var domainEvent in domainEvents)
            {
                await this.PublishEvent(domainEvent);
            }
        }
        protected async Task PublishEvent(IDomainEvent domainEvent)
        {
            await DomainEventDispatcher.Instance.DispatchAsync(domainEvent);
        }

        public abstract Task<TResult> Handle(TCommand request);
    }
}
