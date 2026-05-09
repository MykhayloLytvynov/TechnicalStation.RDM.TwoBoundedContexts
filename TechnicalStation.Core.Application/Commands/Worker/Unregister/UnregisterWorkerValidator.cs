using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Work;
using TechnicalStation.Core.Domain.Worker;

namespace TechnicalStation.Core.Application.Commands.Worker.Unregister
{
    public class UnregisterWorkerValidator : IWorkerValidator
    {
        private IWorkRepository workRepository;

        public UnregisterWorkerValidator(IWorkRepository workRepository)
        {
            this.workRepository = workRepository;
        }

        public async Task Validate(Domain.Worker.Worker worker)
        {
            List<Domain.Work.Work> collection = await this.workRepository.GetCollectionByWorkerId(worker.Id);

            if (collection.Count > 0)
            {
                string message = $"Worker {worker.Id} cannot be deleted because he is connected to following works: {string.Join(';', collection.Select(w=>w.Id))}.";

                throw new DataException(message);
            }
        }
    }
}
