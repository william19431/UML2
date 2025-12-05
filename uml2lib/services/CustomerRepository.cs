using PizzaLibary.Data;
using PizzaLibary.Interfaces;
using PizzaLibary.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.services
{
    public class CustomerRepository : ICustomerRepository


    {
        private Dictionary<string, Customer> _customer;

        

        int ICustomerRepository.Count { get { return _customer.Count; } }

        public CustomerRepository()
        {
            _customer = new Dictionary<string, Customer>();
        }


        public void clubmembers()
        {
            
            
            foreach (var customer in _customer)
            {
                if (customer.Value.ClubMember == true)
                {
                    Console.WriteLine(customer.Value.Name);
                }
            }
           
        }

        public int Count()
        {
            int customeramount = 0;
          foreach (var customer in _customer.Values)
            {
                customeramount++;
            }
          return customeramount;

        }

        public void AddCustomer(Customer customer)
        {
            _customer.Add(customer.Mobile, customer);
        }

        public List<Customer> GetAll()
        {
           
           return _customer.Values.ToList();
        }

        public Customer GetCustomerByMobile(string mobile)
        {
         

            foreach (var customer in _customer)
            {
                if(mobile == customer.Key)
                   
                    return customer.Value;
            }
            return null;
        }
        public void Fromroskilde()
        {
            foreach (var customer in _customer.Values)
            {
                if(customer.Address =="Roskilde")
                {
                    Console.WriteLine(customer.Name + "is from roskilde");
                }
            }


        }


        public void PrintAllCustomers()
        {
            foreach (var customer in _customer)
            {
                Console.WriteLine(customer.Value);
            }
        }

        public void RemoveCustomer(string mobile)
        {
            foreach (var customer in _customer)
            {
                if(mobile == customer.Key)

                {
                    _customer.Remove(mobile);
                }
            }
        }

      
    }
}
