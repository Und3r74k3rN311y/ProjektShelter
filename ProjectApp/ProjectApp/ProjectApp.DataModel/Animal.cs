using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Animal
    {
        private int _animalId;
        private string _name;
        private string _species;
        private int _age;
        private string _breed;
        private string _healthStatus;
        private DateTime _admissionDate;

        public int AnimalId { get => _animalId; set => _animalId = value; }
        public string Name { get => _name; set => _name = value; }
        public string Species { get => _species; set => _species = value; }
        public int Age { get => _age; set => _age = value; }
        public string Breed { get => _breed; set => _breed = value; }
        public string HealthStatus { get => _healthStatus; set => _healthStatus = value; }
        public DateTime AdmissionDate { get => _admissionDate; set => _admissionDate = value; }
    }
}
