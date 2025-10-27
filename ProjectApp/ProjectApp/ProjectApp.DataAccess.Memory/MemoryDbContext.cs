using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory
{
    public class MemoryDbContext
    {
        // "DbSety" - zwykłe listy
        public List<Administrator> Administrators { get; } = new();
        public List<User> Users { get; } = new();
        public List<Employee> Employees { get; } = new();
        public List<Volunteer> Volunteers { get; } = new();
        public List<Shelter> Shelters { get; } = new();
        public List<Animal> Animals { get; } = new();
        public List<Adoption> Adoptions { get; } = new();
        public List<Adopter> Adopters { get; } = new();

        //"SaveChanges" - w pamięci nic nie robi
        public int SaveChanges() => 0;
    }
}
