using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Worker;

namespace TechnicalStation.Core.Application.Commands.Worker
{
    public class WorkerValidator : IWorkerValidator
    {
        private CheckIfWorkerExistsActivity checkIfWorkerExistsActivity;

        public WorkerValidator(IWorkerRepository customerRepository)
        {
            this.checkIfWorkerExistsActivity = new CheckIfWorkerExistsActivity(customerRepository);
        }

        public async Task Validate(Domain.Worker.Worker customer)
        {
            await this.checkIfWorkerExistsActivity.Execute(customer, true);
        }
    }
}
