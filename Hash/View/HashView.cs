using System;
using System.Collections.Generic;
using Hashing.Model;

namespace Hashing.View
{
    public class HashView
    {
        public void ShowChainingResults(List<Customer> customers)
        {
            Console.WriteLine("\nChaining");
            if (customers.Count == 0)
            {
                Console.WriteLine("No purchase history");
                return;
            }

            foreach (var c in customers)
                Console.WriteLine(c);
        }

        public void ShowOpenAddressingResult(Customer customer)
        {
            Console.WriteLine("\nOpen Addressing");
            if (customer == null)
            {
                Console.WriteLine("Customer not found");
                return;
            }

            Console.WriteLine(customer);
        }
    }
}
