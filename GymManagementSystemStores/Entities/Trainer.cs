using GymManagementSystemStores.Entities.Enums;
namespace GymManagementSystemStores.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialty { get; set; }
        public DateTime HireDate { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
