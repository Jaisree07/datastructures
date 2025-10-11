using System;
using Models;
using System.IO;

namespace Controllers
{
    public class BSTController
    {
        private EmployeeNode root;

        public void Insert(Employee emp)
        {
            root = InsertRec(root, emp);
        }

        private EmployeeNode InsertRec(EmployeeNode node, Employee emp)
        {
            if (node == null) return new EmployeeNode(emp);

            if (emp.EmployeeID < node.Data.EmployeeID)
                node.Left = InsertRec(node.Left, emp);
            else if (emp.EmployeeID > node.Data.EmployeeID)
                node.Right = InsertRec(node.Right, emp);

            return node;
        }

        public Employee Search(int id)
        {
            return SearchRec(root, id)?.Data;
        }

        private EmployeeNode SearchRec(EmployeeNode node, int id)
        {
            if (node == null || node.Data.EmployeeID == id) return node;

            if (id < node.Data.EmployeeID)
                return SearchRec(node.Left, id);
            else
                return SearchRec(node.Right, id);
        }

        public void InOrder() => InOrderRec(root);
        private void InOrderRec(EmployeeNode node)
        {
            if (node == null) return;
            InOrderRec(node.Left);
            Console.WriteLine(node.Data);
            InOrderRec(node.Right);
        }

        public void PreOrder() => PreOrderRec(root);
        private void PreOrderRec(EmployeeNode node)
        {
            if (node == null) return;
            Console.WriteLine(node.Data);
            PreOrderRec(node.Left);
            PreOrderRec(node.Right);
        }

        public void PostOrder() => PostOrderRec(root);
        private void PostOrderRec(EmployeeNode node)
        {
            if (node == null) return;
            PostOrderRec(node.Left);
            PostOrderRec(node.Right);
            Console.WriteLine(node.Data);
        }

        public void LoadFromCSV(string path)
        {
            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                var cols = lines[i].Split(',');
                int id = int.Parse(cols[0]);
                string name = cols[1];
                string position = cols[2];
                string department = cols[3];
                int? reportsTo = string.IsNullOrWhiteSpace(cols[4]) ? null : int.Parse(cols[4]);
                double salary = double.Parse(cols[5]);
                DateTime hireDate = DateTime.Parse(cols[6]);
                string location = cols[7];

                Insert(new Employee(id, name, position, department, reportsTo, salary, hireDate, location));
            }
        }
    }
}
