using System;
using System.IO;
using System.Globalization;
using Models;
using Views;

namespace Controllers
{
    public class QueueController
    {
        private SimpleQueue fifo = new SimpleQueue();
        private CircularQueue circular = new CircularQueue(5);
        private PriorityQueue priority = new PriorityQueue();
        private Deque deque = new Deque();
        private QueueView view = new QueueView();

        public void LoadFromCSV(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("CSV not found!");
                return;
            }

            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    var p = lines[i].Split(',');
                    long tweetId = long.Parse(p[0]);
                    string author = p[1];
                    bool inbound = bool.Parse(p[2]);
                    DateTime created = DateTime.ParseExact(
                        p[3],
                        "ddd MMM dd HH:mm:ss K yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None);
                    string text = p[4];

                    var req = new CustomerRequest(tweetId, author, inbound, created, text);

                    fifo.Enqueue(req);
                    circular.Enqueue(req);
                    priority.Enqueue(req);
                    deque.AddRear(req);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error parsing line: {lines[i]}");
                    Console.WriteLine(e.Message);
                }
            }

            Console.WriteLine("CSV data loaded successfully!");
        }

        public void AddRequest(CustomerRequest req)
        {
            fifo.Enqueue(req);
            circular.Enqueue(req);
            priority.Enqueue(req);
            deque.AddRear(req);
        }

        public void ProcessFIFO() => view.DisplayAction("FIFO Processed", fifo.Dequeue());
        public void ProcessPriority() => view.DisplayAction("Priority Processed", priority.Dequeue());
        public void ProcessCircular() => view.DisplayAction("Circular Processed", circular.Dequeue());
        public void ProcessDequeFront() => view.DisplayAction("Deque Front Processed", deque.RemoveFront());
        public void ProcessDequeRear() => view.DisplayAction("Deque Rear Processed", deque.RemoveRear());

        public void ShowAllFIFO() => view.DisplayAll(fifo.GetAll());
    }
}