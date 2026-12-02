using System;

namespace employee_demo
{
    public class HourlyEmployee : Employee
    {
        private float _payrate = 0;
        private float _hoursWorked = 0;

        // getters and setters
        public float GetPayRate()
        {
            return _payrate;
        }
        public void SetPayRate(float payRate)
        {
            _payrate = payRate;
        }

        public float GetHoursWorked()
        {
            return _hoursWorked;
        }
        public void SetHoursWorked(float hoursWorked)
        {
            _hoursWorked = hoursWorked;
        }
        public override float GetPay()
        {
            return _hoursWorked * _payrate;
        }
    }
}
