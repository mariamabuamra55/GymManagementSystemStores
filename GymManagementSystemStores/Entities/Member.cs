namespace GymManagementSystemStores.Entities
{
    public class Member : GymUser
    {
        public string ?Photo { get; set; } = default!;

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
