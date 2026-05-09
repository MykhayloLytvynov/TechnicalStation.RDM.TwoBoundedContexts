using Common.Domain.Rules.Common;
using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Customer.Rules;
using TechnicalStation.Core.Domain.Customer;

namespace TechnicalStation.Core.Application.Commands.Customer.Modify
{
    public class ModifyCustomerCommandHandler : CustomerCommandHandlerBase<ModifyCustomerCommand>
    {
        private ICustomerValidator customerValidator;

        public ModifyCustomerCommandHandler(ICustomerRepository customerRepository) : base(customerRepository)
        {
            this.customerValidator = new CustomerValidator(customerRepository);
        }

        public override async Task Handle(ModifyCustomerCommand command)
        {
            int customerId = command.CustomerId;

            Domain.Customer.Customer existedCustomer = await repository.GetByIdAsync(customerId);

            existedCustomer.UpdateCustomer(command.FirstName, command.LastName, command.Address, 
                command.PhoneNumber,command.TimeStamp, this.customerValidator);

            await repository.UpdateAsync(existedCustomer);

            await this.PublishEvents(existedCustomer.Events);
            
            repository.Free(customerId);
        }

    }
}
