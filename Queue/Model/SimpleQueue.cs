using System.Collections.Generic;

namespace Models
{
    public class SimpleQueue
    {
        private Queue<CustomerRequest> queue = new Queue<CustomerRequest>();

        public void Enqueue(CustomerRequest request)
        {
            queue.Enqueue(request);
        }

        public CustomerRequest Dequeue()
        {
            return queue.Count > 0 ? queue.Dequeue() : null;
        }

        public IEnumerable<CustomerRequest> GetAll()
        {
            return queue;
        }

        public int Count() => queue.Count;
    }
}