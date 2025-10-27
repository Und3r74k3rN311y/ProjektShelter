using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Volunteer : User
    {
        private int _volunteerId;
        private int _hoursWorked;
        private DateTime _joinDate;

        public int VolunteerId { get => _volunteerId; set => _volunteerId = value; }
        public int HoursWorked { get => _hoursWorked; set => _hoursWorked = value; }
        public DateTime JoinDate { get => _joinDate; set => _joinDate = value; }
    }
}
