using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RecursiveApp.Model;

namespace RecursiveApp.Controller
{
    public class HierarchyController
    {
        public List<Employee> Employees { get; private set; } = new List<Employee>();
        public void LoadData(string filePath)
        {
            var lines = File.ReadAllLines(filePath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                var emp = new Employee
                {
                    Employee_ID = int.Parse(parts[0]),
                    Name = parts[1],
                    Position = parts[2],
                    Department = parts[3],
                    Reports_To = string.IsNullOrEmpty(parts[4]) ? (int?)null : int.Parse(parts[4]),
                    Salary = double.Parse(parts[5]),
                    Hire_Date = DateTime.Parse(parts[6]),
                    Location = parts[7]
                };
                Employees.Add(emp);
            }
            foreach (var emp in Employees)
            {
                if (emp.Reports_To.HasValue)
                {
                    var manager = Employees.FirstOrDefault(e => e.Employee_ID == emp.Reports_To.Value);
                    manager?.Subordinates.Add(emp);
                }
            }
        }
        public void DisplayHierarchy(Employee emp, int level = 0)
        {
            Console.WriteLine($"{new string(' ', level * 3)}↳ {emp.Name} ({emp.Position})");
            foreach (var sub in emp.Subordinates)
            {
                DisplayHierarchy(sub, level + 1);
            }
        }
        public Employee GetRoot()
        {
            return Employees.FirstOrDefault(e => e.Reports_To == null);
        }
        public int Factorial(int n)
        {
            if (n == 0 || n == 1) return 1;
            return n * Factorial(n - 1);
        }
        public void TowerOfHanoi(int n, char from, char to, char aux)
        {
            if (n == 1)
            {
                Console.WriteLine($"Move disk 1 from {from} → {to}");
                return;
            }
            TowerOfHanoi(n - 1, from, aux, to);
            Console.WriteLine($"Move disk {n} from {from} → {to}");
            TowerOfHanoi(n - 1, aux, to, from);
        }
    }
}
