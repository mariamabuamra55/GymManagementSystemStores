namespace GymManagementSystemStores.Entities
{
    public class Address
    {
        public int buildingNumber { get; set; }
        public string street { get; set; } =default!;
        public string city { get; set; } = default!;
    }
}
