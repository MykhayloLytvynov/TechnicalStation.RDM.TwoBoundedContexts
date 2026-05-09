using Common.Application.Contract.Dal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Worker.Base;
using TechnicalStation.Core.Application.Commands.Worker.Unregister;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;

namespace TechnicalStation.Core.Application.Commands.Worker.Unregister
{
    public class UnregisterWorkerCommandHandler : WorkerCommandHandlerBase<UnregisterWorkerCommand>
    {
        private UnregisterWorkerValidator unregisterWorkerValidator;

        public UnregisterWorkerCommandHandler(IWorkerRepository repository, IWorkRepository workRepository) : base(repository)
        {
            this.unregisterWorkerValidator = new UnregisterWorkerValidator(workRepository);
        }

        public override async Task Handle(UnregisterWorkerCommand command)
        {
            int workerId = command.WorkerId;

            Domain.Worker.Worker workerToRemove = await this.checkIfExists.Execute(workerId);

            workerToRemove.DeleteWorker(this.unregisterWorkerValidator);

            await repository.DeleteAsync(workerId);

            await this.PublishEvents(workerToRemove.Events);
        }
    }
}
