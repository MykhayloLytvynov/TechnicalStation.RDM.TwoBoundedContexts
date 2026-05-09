using System;
using System.Collections.Generic;
using System.Text;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Application.Commands.Base;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.DAL.Contract;

namespace TechnicalStation.Core.Application.Commands.Work.Base
{
    public abstract class WorkCommandHandlerBase<TCommand> :
        CommandHandlerBase<TCommand, Domain.Work.Work> where TCommand : ICommand
    {
        public WorkCommandHandlerBase(IWorkRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfWorkExistsActivity(repository);
        }
    }

    public abstract class WorkCommandHandlerBase<TCommand, TResult> :
        CommandHandlerBase<TCommand, TResult, Domain.Work.Work> where TCommand : ICommand
    {
        public WorkCommandHandlerBase(IWorkRepository repository) : base(repository)
        {
            checkIfExists = new CheckIfWorkExistsActivity(repository);
        }
    }
}
