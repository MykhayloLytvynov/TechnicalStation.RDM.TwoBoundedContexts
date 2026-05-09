using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Common.Application.Contract.Dal;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.Customer;

namespace TechnicalStation.Core.Application.Commands.Customer
{
    public class CustomerValidator : ICustomerValidator
    {
        private CheckIfCustomerExistsActivity checkIfCustomerExistsActivity;

        public CustomerValidator(ICustomerRepository customerRepository)
        {
            this.checkIfCustomerExistsActivity = new CheckIfCustomerExistsActivity(customerRepository);
        }

        public async Task Validate(Domain.Customer.Customer customer)
        {
            await this.checkIfCustomerExistsActivity.Execute(customer, true);
        }
    }
}
