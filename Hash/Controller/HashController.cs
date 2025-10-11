using System;
using System.Collections.Generic;
using Hashing.Model;

namespace Hashing.Controller
{
    public class HashController
    {
        private const int TABLE_SIZE = 4000;
        private List<Customer>[] chainingTable;
        private Customer[] openAddressTable;

        public HashController()
        {
            chainingTable = new List<Customer>[TABLE_SIZE];
            openAddressTable = new Customer[TABLE_SIZE];
        }

        private int HashFunction(int key)
        {
            return key % TABLE_SIZE;
        }
        public void InsertChaining(Customer c)
        {
            int index = HashFunction(c.CustomerId);
            if (chainingTable[index] == null)
                chainingTable[index] = new List<Customer>();

            chainingTable[index].Add(c);
        }
        public List<Customer> SearchChaining(int customerId)
        {
            int index = HashFunction(customerId);
            var result = new List<Customer>();

            if (chainingTable[index] != null)
            {
                foreach (var c in chainingTable[index])
                {
                    if (c.CustomerId == customerId)
                        result.Add(c);
                }
            }
            return result;
        }
        public void InsertOpenAddressing(Customer c)
        {
            int index = HashFunction(c.CustomerId);
            int start = index;

            while (openAddressTable[index] != null && openAddressTable[index].CustomerId != c.CustomerId)
            {
                index = (index + 1) % TABLE_SIZE;
                if (index == start)
                {
                    Console.WriteLine("Table full");
                    return;
                }
            }
            openAddressTable[index] = c;
        }

        public Customer SearchOpenAddressing(int customerId)
        {
            int index = HashFunction(customerId);
            int start = index;

            while (openAddressTable[index] != null)
            {
                if (openAddressTable[index].CustomerId == customerId)
                    return openAddressTable[index];

                index = (index + 1) % TABLE_SIZE;
                if (index == start) break;
            }
            return null;
        }
    }
}
