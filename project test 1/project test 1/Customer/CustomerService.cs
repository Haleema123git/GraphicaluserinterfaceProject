using System;
using System.Collections.Generic;

namespace Project.Customer
{
    class CustomerService
    {

        private List<CustomerModel> customers;
        private CustomerRepository repository;

        public CustomerService()
        {
            repository = new CustomerRepository();
            customers = repository.LoadCustomers();
        }

        public List<CustomerModel> GetCustomers()
        {
            return customers;
        }

        public bool IsValidCustomer(int id, string name)
        {
            if (id <= 0 || name == null || name == "" || name.Contains("|"))
                return false;
            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].Id == id && customers[i].Name.ToLower() != name.ToLower())
                    return false;
            }
            return true;
        }

        public void AddCustomer(int id, string name)
        {
            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].Id == id)
                    return;
            }
            CustomerModel customer = new CustomerModel(id, name);
            repository.SaveCustomer(customer);
            customers.Add(customer);
        }

        public List<CustomerModel> SearchByName(string name)
        {
            List<CustomerModel> result = new List<CustomerModel>();
            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].Name.ToLower().Contains(name.ToLower()))
                    result.Add(customers[i]);
            }
            return result;
        }

    }


}
