using System;
using employee_demo;

class Program
{
    static void Main(string[] args)
    {
        // Hourly Employee
        HourlyEmployee hourlyEmployee1 = new HourlyEmployee();
        hourlyEmployee1.SetName("John");
        hourlyEmployee1.SetIdNumber("123abc");
        hourlyEmployee1.SetPayRate(15);
        hourlyEmployee1.SetHoursWorked(35);

        // Salary Employee
        SalaryEmployee salaryEmployee1 = new SalaryEmployee();
        salaryEmployee1.SetName("Peter");
        salaryEmployee1.SetIdNumber("456def");
        salaryEmployee1.SetSalary(6000);

        Employee.DisplayEmployeeInfo(hourlyEmployee1);
        Employee.DisplayEmployeeInfo(salaryEmployee1);

    }


}