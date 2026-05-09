using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Work.Base;
using TechnicalStation.Core.Application.Commands.Work.Register;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Application.Commands.Work.Modify
{
    public class ModifyWorkCommandHandler : WorkCommandHandlerBase<ModifyWorkCommand>
    {
        private IOrderRepository orderRepository;
        private IWorkValidator workValidator;
        private IWorkerRepository workerRepository;

        public ModifyWorkCommandHandler(IOrderRepository orderRepository, IWorkerRepository workerRepository, IWorkRepository repository) : base(repository)
        {
            this.orderRepository = orderRepository;
            this.workerRepository = workerRepository;
            this.workValidator = new WorkValidator(repository, workerRepository, orderRepository);
        }

        public override async Task Handle(ModifyWorkCommand command)
        {
            int orderId = command.OrderId;
            Domain.Order.Order order = await this.orderRepository.GetByIdAsync(orderId);

            //Domain.Work.Work work = new Domain.Work.Work(command.WorkId, orderId, command.WorkerId, command.StartDate, command.FinishDate,
            //    command.Cost, command.SupplyExpenses, command.WorkExpenses, command.Description, command.Notes, command.TimeStamp, workValidator);
            //work = await this.repository.GetByIdAsync(work.Id);

            Domain.Work.Work work = order.UpdateWork(command.WorkId, orderId, command.WorkerId, command.StartDate, command.FinishDate,
                command.Cost, command.SupplyExpenses, command.WorkExpenses, command.Description, command.Notes, 
                command.TimeStamp, workValidator);

            await this.repository.UpdateAsync(work);

            await this.PublishEvents(order.Events);

            this.orderRepository.Free(orderId);
        }
    }
}
