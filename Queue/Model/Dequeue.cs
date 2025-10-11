using System.Collections.Generic;

namespace Models
{
    public class Deque
    {
        private LinkedList<CustomerRequest> deque = new LinkedList<CustomerRequest>();

        public void AddFront(CustomerRequest req) => deque.AddFirst(req);
        public void AddRear(CustomerRequest req) => deque.AddLast(req);

        public CustomerRequest RemoveFront()
        {
            if (deque.Count == 0) return null;
            var val = deque.First.Value;
            deque.RemoveFirst();
            return val;
        }

        public CustomerRequest RemoveRear()
        {
            if (deque.Count == 0) return null;
            var val = deque.Last.Value;
            deque.RemoveLast();
            return val;
        }

        public IEnumerable<CustomerRequest> GetAll() => deque;
    }
}