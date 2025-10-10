using System;

namespace IMDbMoviesApp.Model
{
    public class CircularLinkedList
    {
        private Node head;

        public void Insert(Movie movie)
        {
            Node newNode = new Node(movie);
            if (head == null)
            {
                head = newNode;
                head.Next = head;
            }
            else
            {
                Node temp = head;
                while (temp.Next != head) temp = temp.Next;
                temp.Next = newNode;
                newNode.Next = head;
            }
        }

        public void Display()
        {
            if (head == null) return;
            Node temp = head;
            do
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            } while (temp != head);
        }
    }
}
