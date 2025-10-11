using System;
using System.Collections.Generic;

namespace RecursiveApp.Model
{
    public class Employee
    {
        public int Employee_ID { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public int? Reports_To { get; set; }
        public double Salary { get; set; }
        public DateTime Hire_Date { get; set; }
        public string Location { get; set; }

        public List<Employee> Subordinates { get; set; } = new List<Employee>();
    }
}
