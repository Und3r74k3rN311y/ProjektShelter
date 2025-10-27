using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Adopter
    {
        private int _adopterId;
        private string _firstName;
        private string _lastName;
        private string _address;
        private string _phone;
        private List<Adoption> _adoptionHistory = new();

        public int AdopterId { get => _adopterId; set => _adopterId = value; }
        public string FirstName { get => _firstName; set => _firstName = value; }
        public string LastName { get => _lastName; set => _lastName = value; }
        public string Address { get => _address; set => _address = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public List<Adoption> AdoptionHistory { get => _adoptionHistory; set => _adoptionHistory = value; }
    }
}
