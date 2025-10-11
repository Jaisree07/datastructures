using System.Collections.Generic;
using System.Linq;

namespace Models
{
    public class PriorityQueue
    {
        private List<CustomerRequest> list = new List<CustomerRequest>();

        public void Enqueue(CustomerRequest request)
        {
            list.Add(request);
            list = list.OrderByDescending(r => r.Priority).ToList();
        }

        public CustomerRequest Dequeue()
        {
            if (list.Count == 0) return null;
            var req = list[0];
            list.RemoveAt(0);
            return req;
        }

        public IEnumerable<CustomerRequest> GetAll() => list;
        public int Count() => list.Count;
    }
}