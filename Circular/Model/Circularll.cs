using System;

namespace CircularLinkedListMovies.Model
{
    public class CircularLL
    {
        private Node head;

        public CircularLL() {
            head=null; 
        }
        // Display all
        public void Display()
        {
            if (head==null) { 
                Console.WriteLine("List is empty"); 
                return; 
            }
            //temporary pointer
            Node temp=head;
            do { 
                Console.WriteLine(temp.Data); 
                temp=temp.Next; 
            } while (temp!=head);
        }

        // Insert at beginning
        public void InsertFirst(Movie m)
        {
            Node newNode=new Node(m);
            if (head==null) {
                head=newNode; 
                head.Next=head; 
                return; 
            }
            Node temp=head;
            while (temp.Next!=head) 
                temp=temp.Next;
            newNode.Next=head;
            head=newNode;
            temp.Next=head;
        }
        // Insert at end
        public void InsertLast(Movie m)
        {
            Node newNode=new Node(m);
            if (head==null) { 
                head=newNode; 
                head.Next=head; 
                return; 
            }
            Node temp=head;
            while (temp.Next!=head) 
                temp=temp.Next;
            temp.Next=newNode;
            newNode.Next=head;
        }
        // Insert at position
        public void InsertAt(Movie m, int pos)
        {
            if (pos<=1) { 
                InsertFirst(m); 
                return; 
            }
            Node newNode=new Node(m);
            Node temp=head;
            int count=1;
            while (count<pos - 1 && temp.Next!=head) { 
                temp=temp.Next; 
                count++; 
            }
            newNode.Next=temp.Next;
            temp.Next=newNode;
        }
        // Delete by title
        public void Delete(string title)
        {
            if (head==null) 
                return;
            Node temp=head, prev = null;
            do
            {
                if (temp.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    if (prev!=null) { 
                        prev.Next=temp.Next; 
                        if (temp==head) 
                            head=temp.Next; 
                    }
                    else
                    {
                        Node last=head;
                        while (last.Next!=head) 
                            last=last.Next;
                        if (head.Next==head) 
                            head=null;
                        else { 
                            head=head.Next; 
                            last.Next=head; 
                        }
                    }
                    return;
                }
                prev=temp; 
                temp=temp.Next;
            } while (temp!=head);
        }

        // Traverse 
        public void Traverse() { Display(); }

        // Linear search by title
        public Movie Search(string title)
        {
            if (head==null) 
                return null;
            Node temp=head;
            do { 
                if (temp.Data.Title.Equals(title, StringComparison.OrdinalIgnoreCase)) 
                    return temp.Data; 
                temp=temp.Next; 
            } while (temp!=head);
            return null;
        }
    }
}
