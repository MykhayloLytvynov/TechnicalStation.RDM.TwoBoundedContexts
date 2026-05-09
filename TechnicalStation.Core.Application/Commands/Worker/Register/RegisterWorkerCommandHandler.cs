using Common.Application.Contract.Dal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Worker.Base;
using TechnicalStation.Core.Application.Commands.Worker.Register;
using TechnicalStation.Core.Application.Commands.Worker;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Worker;

namespace TechnicalStation.Core.Application.Commands.Worker.Register
{
    public class RegisterWorkerCommandHandler : WorkerCommandHandlerBase<RegisterWorkerCommand, RegisterWorkerCommandResult>
    {
        private IWorkerValidator workerValidator;

        public RegisterWorkerCommandHandler(IWorkerRepository workerRepository) : base(workerRepository)
        {
            this.workerValidator = new WorkerValidator(workerRepository);
        }

        public override async Task<RegisterWorkerCommandResult> Handle(RegisterWorkerCommand command)
        {
            Domain.Worker.Worker worker = new Domain.Worker.Worker(command.FirstName,
            command.LastName,
                command.Address,
                command.PhoneNumber,
            command.Notes,
                this.workerValidator);

            await repository.AddAsync(worker);

            worker.CommitCreation(worker.Id);

            await this.PublishEvents(worker.Events);

            Domain.Worker.Worker existedWorker = await repository.GetByIdAsync(worker.Id, false);

            // The time differs in milliseconds. We can use long int to define timestamp. Or even a version.
            //if (existedWorker.ModifyTime != worker.ModifyTime)
            //{
            //    Console.WriteLine($"Worker {worker.Id} was modified since {worker.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {existedWorker.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            //}

            return new RegisterWorkerCommandResult(existedWorker.Id, existedWorker.ModifyTime);
        }

    }
}
