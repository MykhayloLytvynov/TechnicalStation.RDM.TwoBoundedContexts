using Common.Application.Configuration.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.Application.Bus
{
    public class CommandBus : ICommandBus
    {
        protected readonly Dictionary<Type, object> commandHandlerCollection = new Dictionary<Type, object>();

        /// <summary>
        /// Register command handler
        /// </summary>
        /// <typeparam name="TCommand"></typeparam>
        /// <param name="commandHandler"></param>
        /// <exception cref="Exception"></exception>
        public void Register<TCommand>(ICommandHandler<TCommand> commandHandler) where TCommand : ICommand
        {
            Type type = typeof(TCommand);

            CheckHandler(type, true);

            commandHandlerCollection.Add(type, commandHandler);
        }

        public void Register<TCommand, TResult>(ICommandHandler<TCommand, TResult> commandHandler) where TCommand : ICommand
        {
            Type type = typeof(TCommand);

            CheckHandler(type, true);

            commandHandlerCollection.Add(type, commandHandler);
        }

        public async Task DispatchAsync<TCommand>(TCommand command) where TCommand : ICommand
        {
            Type type = typeof(TCommand);

            CheckHandler(type, false);

            ICommandHandler<TCommand> commandHandler = (ICommandHandler<TCommand>)commandHandlerCollection[type];
            await commandHandler.Handle(command);
        }

        public async Task<TResult> DispatchAsync<TCommand, TResult>(TCommand command) where TCommand : ICommand
        {
            Type type = typeof(TCommand);

            CheckHandler(type, false);

            ICommandHandler<TCommand, TResult> commandHandler = (ICommandHandler<TCommand, TResult>)commandHandlerCollection[type];
            return await commandHandler.Handle(command);
        }

        protected void CheckHandler(Type type, bool throwIfExists)
        {
            if (commandHandlerCollection.ContainsKey(type) && throwIfExists)
            {
                throw new Exception($"The handler is already added for {type.FullName}");
            }

            if (!commandHandlerCollection.ContainsKey(type) && !throwIfExists)
            {
                throw new Exception($"The handler is not added for {type.FullName}");
            }
        }
    }
}
