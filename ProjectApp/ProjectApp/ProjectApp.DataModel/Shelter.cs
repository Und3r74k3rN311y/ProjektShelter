using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Shelter
    {
        private int _shelterId;
        private string _name;
        private string _address;
        private string _phoneNumber;
        private List<Animal> _animals;

        public int ShelterId { get => _shelterId; set => _shelterId = value; }
        public string Name { get => _name; set => _name = value; }
        public string Address { get => _address; set => _address = value; }
        public string PhoneNumber { get => _phoneNumber; set => _phoneNumber = value; }
        public List<Animal> Animals { get => _animals; set => _animals = value; }
    }
}
