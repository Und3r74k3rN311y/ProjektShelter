using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.DataModel
{
    public class Adoption
    {
        private int _adoptionId;
        private Animal _animal;
        private Adopter _adopter;
        private DateTime _date;
        private string _status;

        public int AdoptionId { get => _adoptionId; set => _adoptionId = value; }
        public Animal Animal { get => _animal; set => _animal = value; }
        public Adopter Adopter { get => _adopter; set => _adopter = value; }
        public DateTime Date { get => _date; set => _date = value; }
        public string Status { get => _status; set => _status = value; }
    }
}
