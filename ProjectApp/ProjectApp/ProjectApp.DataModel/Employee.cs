using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Employee : User
    {
        private int _employeeId;
        private string _position;
        private DateTime _hireDate;
        private decimal _salary;

        public int EmployeeId { get => _employeeId; set => _employeeId = value; }
        public string Position { get => _position; set => _position = value; }
        public DateTime HireDate { get => _hireDate; set => _hireDate = value; }
        public decimal Salary { get => _salary; set => _salary = value; }
    }
}
