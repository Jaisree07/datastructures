using System;

namespace IMDbMoviesApp.Model
{
    public class DoublyLinkedList
    {
        private DoublyNode head;

        public void Insert(Movie movie)
        {
            DoublyNode newNode = new DoublyNode(movie);
            if (head == null) head = newNode;
            else
            {
                DoublyNode temp = head;
                while (temp.Next != null) temp = (DoublyNode)temp.Next;
                temp.Next = newNode;
                newNode.Prev = temp;
            }
        }

        public void DisplayForward()
        {
            DoublyNode temp = head;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = (DoublyNode)temp.Next;
            }
        }

        public void DisplayBackward()
        {
            DoublyNode temp = head;
            if (temp == null) return;
            while (temp.Next != null) temp = (DoublyNode)temp.Next;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Prev;
            }
        }
    }
}
