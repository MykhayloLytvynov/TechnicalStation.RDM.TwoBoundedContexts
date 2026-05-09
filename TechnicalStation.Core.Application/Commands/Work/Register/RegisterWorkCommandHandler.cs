using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Work.Register;
using TechnicalStation.Core.Application.Commands.Work;
using TechnicalStation.Core.Application.Commands.Work.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Application.Commands.Work.Register
{
    public class RegisterWorkCommandHandler : WorkCommandHandlerBase<RegisterWorkCommand, RegisterWorkCommandResult>
    {
        private IOrderRepository orderRepository;
        private IWorkValidator workValidator;
        private IWorkerRepository workerRepository;

        public RegisterWorkCommandHandler(IOrderRepository orderRepository, IWorkerRepository workerRepository, IWorkRepository repository) : base(repository)
        {
            this.orderRepository = orderRepository;
            this.workerRepository = workerRepository;
            this.workValidator = new WorkValidator(repository, workerRepository, orderRepository);
        }

        public override async Task<RegisterWorkCommandResult> Handle(RegisterWorkCommand command)
        {
            int orderId = command.OrderId;

            Domain.Order.Order order = await this.orderRepository.GetByIdAsync(orderId);
            

            Domain.Work.Work work = new Domain.Work.Work(orderId, command.WorkerId, command.StartDate, command.FinishDate, 
                command.Cost, command.SupplyExpenses, command.WorkExpenses, command.Description, command.Notes, workValidator);

            await this.repository.AddAsync(work);

            work = await this.repository.GetByIdAsync(work.Id);

            order.AddWork(work);

            await this.PublishEvents(order.Events);

            this.orderRepository.Free(orderId);

            return new RegisterWorkCommandResult(work.OrderId, work.Id, work.ModifyTime);
        }
    }
}
