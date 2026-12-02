using System;
using System.ComponentModel;

namespace employee_demo
{
    public abstract class Employee
    {
        protected string _name;
        protected string _id;
        protected string _address;
        protected string _birthday;

        public string GetName()
        {
            return _name;
        }
        public void SetName(string name)
        {
            _name = name;
        }

        public string GetIdNumber()
        {
            return _id;
        }
        public void SetIdNumber(string idNumber)
        {
            _id = idNumber;
        }

        public string GetAddress()
        {
            return _address;
        }
        public void SetAddress(string address)
        {
            _address = address;
        }

        public string GetBirthday()
        {
            return _birthday;
        }
        public void SetBirthday(string brithday)
        {
            _birthday = brithday;
        }
        public static void DisplayEmployeeInfo(Employee employee)
        {
            float pay = employee.GetPay();
            Console.WriteLine($"{employee.GetName()} will be paid ${pay}.");
        }

        // Virtual and abstract for overiding
        // Abstract function has no body 
        public abstract float GetPay();

    }
}