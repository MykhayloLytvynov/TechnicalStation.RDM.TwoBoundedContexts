using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Contract.Dal;

namespace TechnicalStation.Core.Application.Commands.Customer.Unregister
{
    public class UnregisterCustomerCommandHandler : CustomerCommandHandlerBase<UnregisterCustomerCommand>
    {
        
        public UnregisterCustomerCommandHandler(ICustomerRepository repository) : base(repository)
        {
            //this.carRepository = carRepository;
        }

        public override async Task Handle(UnregisterCustomerCommand command)
        {
            int customerId = command.CustomerId;

            Domain.Customer.Customer customerToRemove = await this.checkIfExists.Execute(customerId);
            customerToRemove.DeleteCustomer();

            await repository.DeleteAsync(customerId);

            await this.PublishEvents(customerToRemove.Events);
        }
    }
}
