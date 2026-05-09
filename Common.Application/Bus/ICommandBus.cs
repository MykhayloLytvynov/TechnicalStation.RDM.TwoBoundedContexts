using Common.Application.Configuration.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.Application.Bus
{
    public interface ICommandBus
    {
        void Register<TCommand>(ICommandHandler<TCommand> command) where TCommand : ICommand;


        void Register<TCommand, TResult>(ICommandHandler<TCommand, TResult> command) where TCommand : ICommand;

        Task DispatchAsync<TCommand>(TCommand command) where TCommand : ICommand;

        Task<TResult> DispatchAsync<TCommand, TResult>(TCommand command) where TCommand : ICommand;
    }
}
