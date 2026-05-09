using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Application.Commands.Work
{
    public class WorkValidator : IWorkValidator
    {
        private CheckIfWorkExistsActivity checkIfWorkExistsActivity;
        private CheckIfWorkerExistsActivity checkIfWorkerExistsActivity;
        private CheckIfOrderExistsActivity checkIfOrderExistsActivity;

        public WorkValidator(IWorkRepository workRepository, IWorkerRepository workerRepository, IOrderRepository orderRepository)
        {
            this.checkIfWorkExistsActivity = new CheckIfWorkExistsActivity(workRepository);
            this.checkIfWorkerExistsActivity = new CheckIfWorkerExistsActivity(workerRepository);
            this.checkIfOrderExistsActivity = new CheckIfOrderExistsActivity(orderRepository);
        }

        public async Task Validate(Domain.Work.Work work)
        {
            await this.checkIfOrderExistsActivity.Execute(work.OrderId);
            await this.checkIfWorkerExistsActivity.Execute(work.WorkerId);
            await this.checkIfWorkExistsActivity.Execute(work, true);
        }
    }
}
