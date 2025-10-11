using System;
using System.Collections.Generic;
using Models;

namespace Views
{
    public class QueueView
    {
        public void DisplayAll(IEnumerable<CustomerRequest> requests)
        {
            foreach (var r in requests)
                Console.WriteLine(r);
        }

        public void DisplayAction(string action, CustomerRequest request)
        {
            if (request == null)
                Console.WriteLine($"{action}: No request available");
            else
                Console.WriteLine($"{action}: {request}");
        }
    }
}