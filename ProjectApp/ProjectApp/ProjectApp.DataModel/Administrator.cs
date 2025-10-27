using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ProjectApp.DataModel
{
    public class Administrator
    {
        private int _administratorId;
        private string _password;
        private int _permissionLevel;
        private List<Shelter> _managedShelters = new();

        public int AdministratorId { get => _administratorId; set => _administratorId = value; }
        public string Password { get => _password; set => _password = value; }
        public int PermissionLevel { get => _permissionLevel; set => _permissionLevel = value; }
        public List<Shelter> ManagedShelters { get => _managedShelters; set => _managedShelters = value; }
    }
}
