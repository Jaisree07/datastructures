using System;

namespace Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public int? ReportsTo { get; set; }
        public double Salary { get; set; }
        public DateTime HireDate { get; set; }
        public string Location { get; set; }

        public Employee(int id, string name, string position, string department,
                        int? reportsTo, double salary, DateTime hireDate, string location)
        {
            EmployeeID = id;
            Name = name;
            Position = position;
            Department = department;
            ReportsTo = reportsTo;
            Salary = salary;
            HireDate = hireDate;
            Location = location;
        }

        public override string ToString()
        {
            return $"{EmployeeID}: {Name} - {Position} ({Department}) - {Location}";
        }
    }

    public class EmployeeNode
    {
        public Employee Data;
        public EmployeeNode Left;
        public EmployeeNode Right;

        public EmployeeNode(Employee emp)
        {
            Data = emp;
        }
    }
}
