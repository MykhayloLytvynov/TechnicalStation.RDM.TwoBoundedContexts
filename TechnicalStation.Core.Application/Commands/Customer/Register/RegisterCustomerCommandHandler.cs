using System;
using System.Threading.Tasks;
using TechnicalStation.Core.Application.Commands.Customer.Base;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Customer;

namespace TechnicalStation.Core.Application.Commands.Customer.Register
{
    public class RegisterCustomerCommandHandler : CustomerCommandHandlerBase<RegisterCustomerCommand, RegisterCustomerCommandResult>
    {
        private ICustomerValidator customerValidator;

        public RegisterCustomerCommandHandler(ICustomerRepository customerRepository) : base(customerRepository)
        {
            this.customerValidator = new CustomerValidator(customerRepository);
        }

        public override async Task<RegisterCustomerCommandResult> Handle(RegisterCustomerCommand command)
        {
            Domain.Customer.Customer customer = new Domain.Customer.Customer(command.FirstName,
                command.LastName,
                command.Address, 
                command.PhoneNumber, 
                this.customerValidator);

            await repository.AddAsync(customer);

            customer.CommitCreation(customer.Id);

            await this.PublishEvents(customer.Events);

            Domain.Customer.Customer existedCustomer = await repository.GetByIdAsync(customer.Id, false);

            // The time differs in milliseconds. We can use long int to define timestamp. Or even a version.
            //if (existedCustomer.ModifyTime != customer.ModifyTime)
            //{
            //    Console.WriteLine($"Customer {customer.Id} was modified since {customer.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")} (Current time: {existedCustomer.ModifyTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}).");
            //}

            return new RegisterCustomerCommandResult(existedCustomer.Id, existedCustomer.ModifyTime);
        }

    }
}
