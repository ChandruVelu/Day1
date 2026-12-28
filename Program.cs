using System;
using System.Collections.Generic;


class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public string Department { get; set; }
}
class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee { EmployeeId = 1, EmployeeName = "John Doe", Department = "HR" },
            new Employee { EmployeeId = 2, EmployeeName = "Jane Smith", Department = "IT" },
            new Employee { EmployeeId = 3, EmployeeName = "Mike Johnson", Department = "Finance" }
        };
        Console.WriteLine("Employee Details:");
        foreach (var employee in employees)
        {
            Console.WriteLine($"ID: {employee.EmployeeId}, Name: {employee.EmployeeName}, Department: {employee.Department}");
        }
        Console.WriteLine($"Total Employees: {employees.Count}");
    }
}