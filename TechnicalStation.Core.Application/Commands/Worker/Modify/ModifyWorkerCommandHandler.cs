using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Work;
using TechnicalStation.Core.Application.Commands.Worker.Base;
using TechnicalStation.Core.Application.Commands.Worker.Register;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Order;
using TechnicalStation.Core.Domain.Worker;

namespace TechnicalStation.Core.Application.Commands.Worker.Modify
{
    public class ModifyWorkerCommandHandler : WorkerCommandHandlerBase<ModifyWorkerCommand>
    {
        private IWorkerValidator workerValidator;
        IWorkerRepository workerRepository;

        public ModifyWorkerCommandHandler(IWorkerRepository workerRepository) : base(workerRepository)
        {
            this.workerRepository = workerRepository;
            this.workerValidator = new WorkerValidator(workerRepository);
        }

        public override async Task Handle(ModifyWorkerCommand command)
        {
            int workerId = command.WorkerId;
            Domain.Worker.Worker existedWorker = await this.workerRepository.GetByIdAsync(workerId);
            Domain.Worker.Worker worker = existedWorker.UpdateWorker(command.WorkerId,
            command.FirstName,
            command.LastName,
            command.Address,
            command.PhoneNumber,
            command.Notes,
            command.TimeStamp,
            this.workerValidator);

            await this.repository.UpdateAsync(worker);

            await this.PublishEvents(worker.Events);

            this.workerRepository.Free(workerId);
        }
    }
}
