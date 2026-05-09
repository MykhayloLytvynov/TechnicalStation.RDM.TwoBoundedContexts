using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;

namespace TechnicalStation.Core.Application.Commands.Worker.Base
{
    public abstract class WorkerCommandHandlerBase<TCommand> :
        CommandHandlerBase<TCommand, Domain.Worker.Worker> where TCommand : ICommand
    {
        public WorkerCommandHandlerBase(IWorkerRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfWorkerExistsActivity(repository);
        }
    }

    public abstract class WorkerCommandHandlerBase<TCommand, TResult> :
        CommandHandlerBase<TCommand, TResult, Domain.Worker.Worker> where TCommand : ICommand
    {
        public WorkerCommandHandlerBase(IWorkerRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfWorkerExistsActivity(repository);
        }
    }
}
