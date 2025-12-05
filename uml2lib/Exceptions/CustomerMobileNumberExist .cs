using PizzaLibary.services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.Exceptions
{
    internal class CustomerMobileNumberExist:Exception
    {
        private CustomerRepository _customerRepository;


    }
}
